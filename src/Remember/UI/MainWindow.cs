using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using Remember.Game;

namespace Remember.UI;

internal sealed class MainWindow : Window
{
    private readonly Plugin plugin;
    private Configuration Config => plugin.Config;

    private DateTime month = new(DateTime.Now.Year, DateTime.Now.Month, 1);
    private DateTime selected = DateTime.Today;
    private string calendarTime = "20:00";
    private string calendarText = "";
    private string calendarError = "";

    private string weeklyText = "";
    private string weeklyTimes = "20:00";
    private int weeklyDays;
    private string weeklyError = "";

    public MainWindow(Plugin plugin) : base("Remember###RememberMain")
    {
        this.plugin = plugin;
        Size = new Vector2(620, 520);
        SizeCondition = ImGuiCond.FirstUseEver;
    }

    public override void Draw()
    {
        if (!ImGui.BeginTabBar("tabs")) return;
        Tab("tabAlerts", "a", Alerts);
        Tab("tabAgenda", "g", Agenda);
        Tab("tabVoice", "v", VoiceTab);
        Tab("tabLanguage", "l", LanguageTab);
        Tab("tabSettings", "s", Settings);
        ImGui.EndTabBar();
    }

    private static void Tab(string key, string id, Action body)
    {
        if (!ImGui.BeginTabItem($"{Loc.T(key)}###{id}")) return;
        ImGui.Spacing();
        body();
        ImGui.EndTabItem();
    }

    private bool Check(string key, bool value, out bool result)
    {
        result = value;
        return ImGui.Checkbox($"{Loc.T(key)}##{key}", ref result);
    }

    private void Alerts()
    {
        ImGui.TextWrapped(Loc.T("alertsHelp"));
        ImGui.Separator();

        if (Check("aGear", Config.Gear, out var v)) { Config.Gear = v; Config.Save(); }
        var damage = Config.GearDamagePercent;
        ImGui.SetNextItemWidth(200);
        if (ImGui.SliderInt($"{Loc.T("damage")}##damage", ref damage, 10, 99, "%d%%")) { Config.GearDamagePercent = damage; Config.Save(); }
        Line("gear");

        if (Check("aSquadMission", Config.SquadMission, out v)) { Config.SquadMission = v; Config.Save(); }
        Line("squadMission");
        if (Check("aSquadTraining", Config.SquadTraining, out v)) { Config.SquadTraining = v; Config.Save(); }
        Line("squadTraining");
        if (Check("aRetainer", Config.Retainers, out v)) { Config.Retainers = v; Config.Save(); }
        Line("retainer");
        if (Check("aVoyage", Config.Voyages, out v)) { Config.Voyages = v; Config.Save(); }
        Line("voyage");
        if (Check("aSpiritbond", Config.Spiritbond, out v)) { Config.Spiritbond = v; Config.Save(); }
        Line("spiritbond");
        if (Check("aInventory", Config.Inventory, out v)) { Config.Inventory = v; Config.Save(); }
        Line("inventory");
        if (Check("aLeves", Config.Leves, out v)) { Config.Leves = v; Config.Save(); }
        Line("leves");
        if (Check("aMap", Config.TreasureMap, out v)) { Config.TreasureMap = v; Config.Save(); }
        Line("map");
        if (Check("aBingo", Config.WondrousTails, out v)) { Config.WondrousTails = v; Config.Save(); }
        Line("bingo");

        if (Check("aWater", Config.Water, out v)) { Config.Water = v; Config.Save(); }
        var minutes = Config.WaterMinutes;
        ImGui.SetNextItemWidth(120);
        if (ImGui.InputInt($"{Loc.T("waterEvery")}##waterMin", ref minutes))
        {
            Config.WaterMinutes = Math.Clamp(minutes, 5, 600);
            Config.Save();
        }

        Line("water");
    }

    // The editable line of one alert.
    private void Line(string key)
    {
        var id = Loc.TextKey(key);
        var text = Config.CustomTexts.TryGetValue(id, out var own) ? own : Loc.T(key);
        var button = ImGui.CalcTextSize(Loc.T("restore")).X + 30;
        ImGui.SetNextItemWidth(-button);
        if (ImGui.InputText($"##text{key}", ref text, 500)) Config.CustomTexts[id] = text;
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            if (string.IsNullOrWhiteSpace(text) || text == Loc.T(key)) Config.CustomTexts.Remove(id);
            Config.Save();
        }

        ImGui.SameLine();
        if (ImGui.SmallButton($"{Loc.T("restore")}##reset{key}")) { Config.CustomTexts.Remove(id); Config.Save(); }
        if (Loc.T(key).Contains("{0}")) ImGui.TextDisabled(Loc.T("names"));
        ImGui.Spacing();
    }

    private void Agenda()
    {
        if (!ImGui.BeginTabBar("agenda")) return;
        Tab("tabCalendar", "cal", Calendar);
        Tab("tabWeekly", "week", Weekly);
        ImGui.EndTabBar();
    }

    private void LanguageTab()
    {
        for (var i = 0; i < Loc.LanguageNames.Length; i++)
        {
            if (!ImGui.RadioButton(Loc.LanguageNames[i], (int)Config.Language == i)) continue;
            Config.Language = (Language)i;
            Loc.Current = Config.Language;
            Config.Save();
        }
    }

    private void Calendar()
    {
        var culture = CultureInfo.GetCultureInfo(Loc.Current switch
        {
            Language.Japanese => "ja-JP",
            Language.English => "en-US",
            Language.German => "de-DE",
            Language.French => "fr-FR",
            _ => "pt-BR",
        });

        if (ImGui.ArrowButton("prev", ImGuiDir.Left)) month = month.AddMonths(-1);
        ImGui.SameLine();
        if (ImGui.ArrowButton("next", ImGuiDir.Right)) month = month.AddMonths(1);
        ImGui.SameLine();
        ImGui.Text(month.ToString("Y", culture));

        if (ImGui.BeginTable("month", 7, ImGuiTableFlags.Borders | ImGuiTableFlags.SizingStretchSame))
        {
            foreach (var day in Loc.T("weekdays").Split(','))
            {
                ImGui.TableNextColumn();
                ImGui.Text(day);
            }

            for (var i = 0; i < (int)month.DayOfWeek; i++) ImGui.TableNextColumn();
            for (var d = 1; d <= DateTime.DaysInMonth(month.Year, month.Month); d++)
            {
                ImGui.TableNextColumn();
                var date = new DateTime(month.Year, month.Month, d);
                var has = Config.Calendar.Any(r => r.When.Date == date && !r.Done);
                if (ImGui.Selectable($"{d}{(has ? " *" : "")}##day{d}", selected == date)) selected = date;
            }

            ImGui.EndTable();
        }

        ImGui.Text($"{Loc.T("date")}: {selected.ToString("d", culture)}");
        ImGui.SetNextItemWidth(80);
        ImGui.InputText($"{Loc.T("time")}##ct", ref calendarTime, 5);
        ImGui.SetNextItemWidth(360);
        ImGui.InputText($"{Loc.T("text")}##cx", ref calendarText, 200);
        if (ImGui.Button($"{Loc.T("add")}##cadd"))
        {
            if (calendarText.Trim().Length > 0 && Scheduler.TryParseTime(calendarTime, out var minutes) &&
                selected.AddMinutes(minutes) > DateTime.Now)
            {
                Config.Calendar.Add(new CalendarReminder { When = selected.AddMinutes(minutes), Text = calendarText.Trim() });
                Config.Save();
                calendarText = "";
                calendarError = "";
            }
            else calendarError = "invalid";
        }

        if (calendarError.Length > 0) ImGui.TextWrapped(Loc.T(calendarError));
        ImGui.Separator();

        CalendarReminder? remove = null;
        foreach (var r in Config.Calendar.Where(r => r.When.Date == selected).OrderBy(r => r.When))
        {
            if (ImGui.SmallButton($"{Loc.T("remove")}##{r.Id}")) remove = r;
            ImGui.SameLine();
            ImGui.TextWrapped($"{r.When:HH:mm}  {r.Text}{(r.Done ? $"  ({Loc.T("done")})" : "")}");
        }

        if (remove != null) { Config.Calendar.Remove(remove); Config.Save(); }
    }

    private void Weekly()
    {
        ImGui.SetNextItemWidth(360);
        ImGui.InputText($"{Loc.T("text")}##wx", ref weeklyText, 200);
        var names = Loc.T("weekdays").Split(',');
        for (var i = 0; i < 7; i++)
        {
            var on = (weeklyDays & (1 << i)) != 0;
            if (ImGui.Checkbox($"{names[i]}##d{i}", ref on)) weeklyDays ^= 1 << i;
            if (i < 6) ImGui.SameLine();
        }

        ImGui.SetNextItemWidth(240);
        ImGui.InputText($"{Loc.T("times")}##wt", ref weeklyTimes, 100);
        if (ImGui.Button($"{Loc.T("add")}##wadd"))
        {
            var times = new List<int>();
            var ok = true;
            foreach (var part in weeklyTimes.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (Scheduler.TryParseTime(part, out var m)) times.Add(m);
                else ok = false;
            }

            if (ok && times.Count > 0 && weeklyDays != 0 && weeklyText.Trim().Length > 0)
            {
                Config.Weekly.Add(new WeeklyReminder
                {
                    Text = weeklyText.Trim(), Days = weeklyDays, ActiveFrom = DateTime.Now,
                    Times = times.Distinct().OrderBy(t => t).ToList(),
                });
                Config.Save();
                weeklyText = "";
                weeklyError = "";
            }
            else weeklyError = "invalidWeekly";
        }

        if (weeklyError.Length > 0) ImGui.TextWrapped(Loc.T(weeklyError));
        ImGui.Separator();

        WeeklyReminder? remove = null;
        foreach (var r in Config.Weekly)
        {
            var on = r.Enabled;
            if (ImGui.Checkbox($"##on{r.Id}", ref on))
            {
                r.Enabled = on;
                if (on) r.ActiveFrom = DateTime.Now;
                Config.Save();
            }

            ImGui.SameLine();
            if (ImGui.SmallButton($"{Loc.T("remove")}##{r.Id}")) remove = r;
            ImGui.SameLine();
            var days = string.Join(" ", Enumerable.Range(0, 7).Where(i => (r.Days & (1 << i)) != 0).Select(i => names[i]));
            ImGui.TextWrapped($"{r.Text}  |  {days}  |  {string.Join(", ", r.Times.Select(Scheduler.FormatTime))}");
        }

        if (remove != null) { Config.Weekly.Remove(remove); Config.Save(); }
    }

    private void VoiceTab()
    {
        if (Service.Objects.LocalPlayer == null || !Service.PlayerState.IsLoaded)
        {
            ImGui.TextWrapped(Loc.T("noCharacter"));
            return;
        }

        var data = Config.Character(Service.PlayerState.ContentId);
        var voice = plugin.Voice;
        ImGui.TextWrapped(Loc.T("voiceHelp"));
        ImGui.Spacing();

        if (voice.Learning == Voice.LearnState.Listening)
            ImGui.Text(Loc.T("listening"));
        else if (ImGui.Button($"{Loc.T("useVoice")}##learn", new Vector2(220, 36)))
            plugin.LearnVoice();

        var ready = data.VoicePath.Length > 0 && data.VoiceOwner == Plugin.VoiceOwner();
        ImGui.TextWrapped(Loc.T(voice.Learning == Voice.LearnState.Failed ? "learnFailed" : ready ? "voiceReady" : "voiceMissing"));
        if (ready && ImGui.Button($"{Loc.T("play")}##current")) voice.Play(data.VoicePath, data.VoiceIndex, Config.Volume);

        var volume = Config.Volume;
        ImGui.SetNextItemWidth(200);
        if (ImGui.SliderFloat($"{Loc.T("volume")}##vol", ref volume, 0f, 1f, "%.2f")) { Config.Volume = volume; Config.Save(); }

        ImGui.Separator();
        if (!ImGui.CollapsingHeader($"{Loc.T("advanced")}###advanced")) return;

        ImGui.TextWrapped(Loc.T("advancedHelp"));
        if (voice.Capturing)
            ImGui.Text(string.Format(Loc.T("capturing"), (int)(voice.CaptureUntil - DateTime.UtcNow).TotalSeconds));
        else if (ImGui.Button($"{Loc.T("capture")}##cap"))
            voice.StartCapture();

        for (var i = 0; i < voice.Captured.Count; i++)
        {
            var clip = voice.Captured[i];
            if (ImGui.SmallButton($"{Loc.T("play")}##p{i}")) voice.Play(clip.Path, clip.Index, Config.Volume);
            ImGui.SameLine();
            if (ImGui.SmallButton($"{Loc.T("use")}##u{i}")) Choose(clip.Path, clip.Index);
            ImGui.SameLine();
            ImGui.Text($"{FileName(clip.Path)} #{clip.Index}");
        }
    }

    private void Choose(string path, int index)
        => plugin.SetVoice(Service.PlayerState.ContentId, path, index, Plugin.VoiceOwner());

    private static string FileName(string path) => path[(path.LastIndexOf('/') + 1)..];

    private void Settings()
    {
        if (Check("enabled", Config.Enabled, out var v)) { Config.Enabled = v; Config.Save(); }

        if (Check("emote", Config.ThinkEmote, out v)) { Config.ThinkEmote = v; Config.Save(); }

        var duration = Config.DurationSeconds;
        ImGui.SetNextItemWidth(220);
        if (ImGui.SliderInt($"{Loc.T("duration")}##dur", ref duration, 4, 30)) { Config.DurationSeconds = duration; Config.Save(); }

        Slider("size", Config.BubbleScale, 0.5f, 2f, x => Config.BubbleScale = x);
        Slider("offsetX", Config.OffsetX, -400f, 400f, x => Config.OffsetX = x);
        Slider("offsetY", Config.OffsetY, -400f, 400f, x => Config.OffsetY = x);

        ImGui.Spacing();
        if (ImGui.Button($"{Loc.T("test")}##test")) plugin.Test();
    }

    private void Slider(string key, float value, float min, float max, Action<float> set)
    {
        ImGui.SetNextItemWidth(220);
        if (!ImGui.SliderFloat($"{Loc.T(key)}##{key}", ref value, min, max, "%.2f")) return;
        set(value);
        Config.Save();
    }
}
