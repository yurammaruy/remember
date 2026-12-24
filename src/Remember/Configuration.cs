using System;
using System.Collections.Generic;
using Dalamud.Configuration;

namespace Remember;

[Serializable]
public class CharacterData
{
    public string VoicePath { get; set; } = "";
    public int VoiceIndex { get; set; }

    /// <summary>Race, gender and voice the sound was chosen for; a Fantasia changes them.</summary>
    public string VoiceOwner { get; set; } = "";

    // Timers only readable near the bell / in the workshop, so they are kept here.
    public Dictionary<string, uint> Retainers { get; set; } = new();
    public Dictionary<string, uint> Vessels { get; set; } = new();
}

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 1;
    public bool Enabled { get; set; } = true;
    public Language Language { get; set; } = Language.PortugueseBrazil;

    public bool Gear { get; set; } = true;
    public int GearDamagePercent { get; set; } = 70;
    public bool SquadMission { get; set; } = true;
    public bool SquadTraining { get; set; } = true;
    public bool Retainers { get; set; } = true;
    public bool Voyages { get; set; } = true;
    public bool Spiritbond { get; set; } = true;
    public bool Inventory { get; set; } = true;
    public bool Leves { get; set; } = true;
    public bool TreasureMap { get; set; }
    public bool WondrousTails { get; set; } = true;
    public bool Water { get; set; } = true;
    public int WaterMinutes { get; set; } = 90;
    /// <summary>The player's own lines, keyed by language and alert.</summary>
    public Dictionary<string, string> CustomTexts { get; set; } = new();

    public int DurationSeconds { get; set; } = 10;
    public float BubbleScale { get; set; } = 1f;
    public float OffsetX { get; set; }
    public float OffsetY { get; set; } = -30f;
    public bool ThinkEmote { get; set; } = true;
    public float Volume { get; set; } = 1f;

    public List<CalendarReminder> Calendar { get; set; } = new();
    public List<WeeklyReminder> Weekly { get; set; } = new();
    public Dictionary<ulong, CharacterData> Characters { get; set; } = new();

    public CharacterData Character(ulong id)
    {
        if (!Characters.TryGetValue(id, out var data)) Characters[id] = data = new CharacterData();
        return data;
    }

    public void Save() => Service.PluginInterface.SavePluginConfig(this);
}
