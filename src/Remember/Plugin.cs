using System;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Remember.Game;
using Remember.UI;

namespace Remember;

public sealed class Plugin : IDalamudPlugin
{
    private const string Command = "/remember";
    private const string TestCommand = "/remembertest";

    internal Configuration Config { get; }
    internal Voice Voice { get; } = new();

    private bool triedLearning;

    private readonly Bubble bubble;
    private readonly MainWindow window;
    private readonly WindowSystem windows = new("Remember");
    private readonly AlertTracker tracker = new();

    // Alerts queue by key so a repeat never piles up behind itself.
    private readonly List<(string Key, string Text)> queue = new();
    private (string Key, string Text)? showing;
    private DateTime shownAt;
    private DateTime nextBubble;
    private DateTime nextScan;
    private DateTime scanFrom;
    private ulong character;
    private string lastTest = "";
    private DateTime waterLast = DateTime.UtcNow;

    public Plugin(IDalamudPluginInterface pluginInterface)
    {
        pluginInterface.Create<Service>();
        Config = pluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        Loc.Current = Config.Language;

        bubble = new Bubble();
        window = new MainWindow(this);
        windows.AddWindow(window);

        Service.Commands.AddHandler(Command, new CommandInfo(OnCommand) { HelpMessage = Loc.T("command") });
        Service.Commands.AddHandler(TestCommand, new CommandInfo((_, _) => Test()) { HelpMessage = Loc.T("commandTest") });
        Service.ClientState.Logout += OnLogout;
        pluginInterface.UiBuilder.Draw += Draw;
        pluginInterface.UiBuilder.OpenMainUi += Open;
        pluginInterface.UiBuilder.OpenConfigUi += Open;
        Service.Framework.Update += Update;
    }

    private void Open() => window.IsOpen = true;

    private void OnCommand(string command, string args) => window.Toggle();

    // Only a real logout starts a new session; teleporting must not repeat the alerts.
    private void OnLogout(int type, int code) => character = 0;

    /// <summary>A made-up reminder, different from the previous one.</summary>
    internal void Test()
    {
        var choices = Loc.ThoughtKeys.Where(k => k != lastTest).ToArray();
        lastTest = choices[Random.Shared.Next(choices.Length)];
        var names = lastTest == "voyage" ? "Nautilus" : "Tataru";
        Enqueue("test", Loc.Thought(lastTest, Config.CustomTexts, names));
    }

    private void Enqueue(string key, string text)
    {
        queue.RemoveAll(q => q.Key == key);
        queue.Add((key, text));
    }

    private static bool Blocked()
    {
        var c = Service.Condition;
        return c[ConditionFlag.InCombat] || c[ConditionFlag.BetweenAreas] || c[ConditionFlag.BetweenAreas51] ||
               c[ConditionFlag.WatchingCutscene] || c[ConditionFlag.WatchingCutscene78] ||
               c[ConditionFlag.OccupiedInCutSceneEvent];
    }

    private void Update(IFramework framework)
    {
        Voice.Update();

        if (!Service.ClientState.IsLoggedIn || !Service.PlayerState.IsLoaded || Service.Objects.LocalPlayer == null)
            return;

        var now = DateTime.Now;
        var utc = DateTime.UtcNow;
        if (character != Service.PlayerState.ContentId)
        {
            character = Service.PlayerState.ContentId;
            tracker.Reset();
            queue.Clear();
            showing = null;
            triedLearning = false;
            waterLast = utc; // the first sip reminder comes one interval after login
            Voice.Reset();
            scanFrom = utc.AddSeconds(15); // let the game finish loading inventory and timers
        }

        if (utc < scanFrom) return;

        if (utc >= nextScan)
        {
            nextScan = utc.AddSeconds(5);
            if (Config.Enabled) Scan(now);
        }

        Advance(utc);
    }

    private void Scan(DateTime now)
    {
        try
        {
            var data = Config.Character(character);
            var changed = Detectors.Cache(data);
            foreach (var alert in Detectors.Scan(Config, data))
            {
                var say = alert.IsGear
                    ? tracker.Gear(alert.Key, alert.Active, alert.Cleared)
                    : tracker.Event(alert.Key, alert.Active, alert.Cleared);
                if (say) Enqueue(alert.Key, alert.Text);
                else if (alert.Active.Count == 0) queue.RemoveAll(q => q.Key == alert.Key); // solved while waiting
            }

            var utc = DateTime.UtcNow;
            if (!Config.Water) waterLast = utc;
            else if (utc - waterLast >= TimeSpan.FromMinutes(Config.WaterMinutes))
            {
                waterLast = utc;
                Enqueue("water", Loc.Thought("water", Config.CustomTexts));
            }

            foreach (var r in Scheduler.DueCalendar(Config.Calendar, now))
            {
                Enqueue(r.Id.ToString(), r.Text);
                changed = true;
            }

            foreach (var r in Scheduler.DueWeekly(Config.Weekly, now))
            {
                Enqueue(r.Id.ToString(), r.Text);
                changed = true;
            }

            if (changed) Config.Save();
        }
        catch (Exception e)
        {
            Service.Log.Error(e, "Scan failed");
        }
    }

    private void Advance(DateTime utc)
    {
        if (showing is { } current)
        {
            if (Blocked())
            {
                // Combat started: hide now, say it again afterwards.
                queue.Insert(0, current);
                showing = null;
            }
            else if (utc - shownAt >= TimeSpan.FromSeconds(Config.DurationSeconds))
            {
                showing = null;
                nextBubble = utc.AddSeconds(3);
            }

            return;
        }

        if (queue.Count == 0 || utc < nextBubble || Blocked()) return;

        showing = queue[0];
        queue.RemoveAt(0);
        shownAt = utc;

        Think();
    }

    private void Think()
    {
        var data = Config.Character(character);
        var owner = VoiceOwner();
        if (data.VoicePath.Length > 0 && data.VoiceOwner != owner)
        {
            data.VoicePath = "";
            triedLearning = false;
            Config.Save();
        }

        // First time: /huh alone teaches us the sound (and already says it). Afterwards: /think + sound.
        if (data.VoicePath.Length == 0 && Config.ThinkEmote && !triedLearning)
        {
            // If the emote cannot run now (mounted, busy), try again on the next reminder.
            if (LearnVoice())
            {
                triedLearning = true;
                return;
            }
        }

        // The sound is played apart from the character, so the /think animation does not cut it.
        if (Config.ThinkEmote) Emotes.Perform("/think");
        Voice.Play(data.VoicePath, data.VoiceIndex, Config.Volume);
    }

    internal static unsafe string VoiceOwner()
    {
        var player = Service.Objects.LocalPlayer;
        if (player == null) return "";
        var custom = player.Customize;
        var voice = ((FFXIVClientStructs.FFXIV.Client.Game.Character.Character*)player.Address)->Vfx.VoiceId;
        return $"{custom[0]}-{custom[1]}-{custom[4]}-{voice}";
    }

    internal bool LearnVoice()
    {
        var id = character;
        var owner = VoiceOwner();
        return Voice.LearnFromHuh(clip => SetVoice(id, clip.Path, clip.Index, owner));
    }

    internal void SetVoice(ulong id, string path, int index, string owner)
    {
        var data = Config.Character(id);
        data.VoicePath = path;
        data.VoiceIndex = index;
        data.VoiceOwner = owner;
        Config.Save();
    }

    private void Draw()
    {
        windows.Draw();
        if (showing is not { } current || Blocked() || Service.GameGui.GameUiHidden) return;

        var age = (float)(DateTime.UtcNow - shownAt).TotalSeconds;
        var alpha = Math.Clamp(Math.Min(age / 0.3f, (Config.DurationSeconds - age) / 0.5f), 0f, 1f);
        bubble.Draw(current.Text, Config, alpha);
    }

    public void Dispose()
    {
        Service.Framework.Update -= Update;
        Service.PluginInterface.UiBuilder.Draw -= Draw;
        Service.PluginInterface.UiBuilder.OpenMainUi -= Open;
        Service.PluginInterface.UiBuilder.OpenConfigUi -= Open;
        Service.Commands.RemoveHandler(Command);
        Service.Commands.RemoveHandler(TestCommand);
        Service.ClientState.Logout -= OnLogout;
        windows.RemoveAllWindows();
        bubble.Dispose();
    }
}
