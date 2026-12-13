using System;
using System.Collections.Generic;
using System.Numerics;
using FFXIVClientStructs.FFXIV.Client.Sound;

namespace Remember.Game;

/// <summary>
/// Plays sounds from the game's own voice files. To find which one, it watches the list of
/// sounds the game is playing. Nothing from the game is copied or shipped.
/// </summary>
internal sealed unsafe class Voice
{
    public readonly record struct Clip(string Path, int Index);

    public enum LearnState { Idle, Listening, Learned, Failed }

    public readonly List<Clip> Captured = new();
    public DateTime CaptureUntil { get; private set; }
    public bool Capturing => DateTime.UtcNow < CaptureUntil;

    public LearnState Learning { get; private set; }
    private DateTime learnUntil;
    private Action<Clip>? learned;
    private readonly HashSet<Clip> before = new();

    public void StartCapture()
    {
        Captured.Clear();
        CaptureUntil = DateTime.UtcNow.AddSeconds(60);
    }

    /// <summary>Performs /huh and remembers the voice sound it makes.</summary>
    public bool LearnFromHuh(Action<Clip> onLearned)
    {
        if (Learning == LearnState.Listening) return false;

        before.Clear();
        foreach (var (clip, _) in PlayingVoices()) before.Add(clip);

        if (!Emotes.Perform("/huh"))
        {
            Learning = LearnState.Failed;
            return false;
        }

        learned = onLearned;
        learnUntil = DateTime.UtcNow.AddSeconds(5);
        Learning = LearnState.Listening;
        return true;
    }

    /// <summary>Forget a pending lesson, e.g. when the character changes.</summary>
    public void Reset()
    {
        Learning = LearnState.Idle;
        learned = null;
        CaptureUntil = default;
        Captured.Clear();
    }

    /// <summary>Called every frame.</summary>
    public void Update()
    {
        var listening = Learning == LearnState.Listening;
        if (!listening && !Capturing) return;

        foreach (var (clip, own) in PlayingVoices())
        {
            if (Capturing && !Captured.Contains(clip) && Captured.Count < 100) Captured.Add(clip);
            if (!listening || !own || before.Contains(clip)) continue;

            Service.Log.Information($"Voice learned from /huh: {clip.Path} #{clip.Index}");
            Learning = LearnState.Learned;
            listening = false;
            learned?.Invoke(clip);
        }

        if (listening && DateTime.UtcNow > learnUntil)
        {
            Service.Log.Warning("No voice sound was seen after /huh");
            Learning = LearnState.Failed;
        }
    }

    // Own = the sound belongs to the local player.
    private static List<(Clip Clip, bool Own)> PlayingVoices()
    {
        var found = new List<(Clip, bool)>();
        var manager = SoundManager.Instance();
        var player = Service.Objects.LocalPlayer;
        if (manager == null || player == null) return found;

        var data = manager->ActiveSoundDataListHead;
        // The pool has 256 entries; the limit also guards against a list changing under us.
        for (var i = 0; data != null && i < 256; i++, data = (SoundData*)data->Next)
        {
            var handle = data->SoundResourceHandle;
            if (!data->IsActive || handle == null) continue;

            var path = handle->FileName.ToString();
            var start = path.IndexOf("sound/voice/", StringComparison.OrdinalIgnoreCase);
            if (start < 0) continue;

            var at = new Vector3(data->PosX, data->PosY, data->PosZ);
            var own = data->IsLocalPlayer || (data->IsPositional && Vector3.Distance(at, player.Position) < 1.5f);
            found.Add((new Clip(path[start..], (int)data->SoundNumber), own));
        }

        return found;
    }

    private static readonly Dictionary<string, int> Counts = new();

    private static int SoundCount(string path)
    {
        if (Counts.TryGetValue(path, out var count)) return count;
        try
        {
            var file = Service.Data.GetFile(path);
            count = file == null ? 0 : Scd.SoundCount(file.Data);
        }
        catch (Exception e)
        {
            Service.Log.Warning(e, $"Could not read {path}");
            count = 0;
        }

        return Counts[path] = count;
    }

    public void Play(string path, int index, float volume)
    {
        if (string.IsNullOrEmpty(path) || index < 0 || index >= SoundCount(path)) return;
        var manager = SoundManager.Instance();
        if (manager == null) return;
        manager->PlaySound(path, volume, 0, 0f, 0f, 0f, 1f, 0, (uint)index, true,
            SoundVolumeCategory.Player, false, -1, false, false, false, false);
    }
}
