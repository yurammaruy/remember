// Logic with no game dependencies, so it can be tested outside FFXIV.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Remember;

[Serializable]
public class CalendarReminder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime When { get; set; }
    public string Text { get; set; } = "";
    public bool Done { get; set; }
}

[Serializable]
public class WeeklyReminder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Text { get; set; } = "";
    public bool Enabled { get; set; } = true;

    /// <summary>Bit 0 = Sunday ... bit 6 = Saturday.</summary>
    public int Days { get; set; }

    /// <summary>Minutes after midnight, local time.</summary>
    public List<int> Times { get; set; } = new();

    /// <summary>Occurrences before this moment are ignored.</summary>
    public DateTime ActiveFrom { get; set; }

    public DateTime LastFired { get; set; }
}

public static class Scheduler
{
    /// <summary>How late a weekly reminder may still show (e.g. after logging in).</summary>
    public static readonly TimeSpan WeeklyGrace = TimeSpan.FromMinutes(60);

    public static List<CalendarReminder> DueCalendar(IEnumerable<CalendarReminder> all, DateTime now)
    {
        var due = all.Where(r => !r.Done && r.When <= now).OrderBy(r => r.When).ToList();
        foreach (var r in due) r.Done = true;
        return due;
    }

    public static List<WeeklyReminder> DueWeekly(IEnumerable<WeeklyReminder> all, DateTime now)
    {
        var due = new List<WeeklyReminder>();
        foreach (var r in all)
        {
            if (!r.Enabled) continue;
            DateTime? latest = null;
            // Yesterday is checked too, so 23:50 still shows at 00:10.
            foreach (var day in new[] { now.Date.AddDays(-1), now.Date })
            {
                if ((r.Days & (1 << (int)day.DayOfWeek)) == 0) continue;
                foreach (var minutes in r.Times)
                {
                    var at = day.AddMinutes(minutes);
                    if (at > now || now - at > WeeklyGrace) continue;
                    if (at < r.ActiveFrom || at <= r.LastFired) continue;
                    if (latest == null || at > latest) latest = at;
                }
            }

            if (latest == null) continue;
            r.LastFired = latest.Value;
            due.Add(r);
        }

        return due;
    }

    public static bool TryParseTime(string text, out int minutes)
    {
        minutes = 0;
        if (!TimeSpan.TryParseExact(text.Trim(), new[] { @"h\:mm", @"hh\:mm" }, CultureInfo.InvariantCulture, out var t))
            return false;
        if (t.TotalHours >= 24) return false;
        minutes = (int)t.TotalMinutes;
        return true;
    }

    public static string FormatTime(int minutes) => $"{minutes / 60:00}:{minutes % 60:00}";
}

/// <summary>
/// Decides when an alert is worth saying: once per session, then only when it happens again.
/// </summary>
public class AlertTracker
{
    private readonly Dictionary<string, HashSet<string>> said = new();
    private readonly HashSet<string> latched = new();

    private HashSet<string> Items(string key)
        => said.TryGetValue(key, out var set) ? set : said[key] = new HashSet<string>();

    /// <summary>For events: speaks for each new item. Items in <paramref name="cleared"/> may speak again.</summary>
    public bool Event(string key, IEnumerable<string> active, IEnumerable<string> cleared)
    {
        var set = Items(key);
        set.ExceptWith(cleared);
        var fresh = false;
        foreach (var item in active) fresh |= set.Add(item);
        return fresh;
    }

    /// <summary>
    /// For equipped gear: speaks once, and again only after a bad piece was seen fixed.
    /// Swapping to another gear set does not count as fixing.
    /// </summary>
    public bool Gear(string key, IReadOnlyCollection<string> bad, IReadOnlyCollection<string> good)
    {
        var set = Items(key);
        var repaired = good.Any(set.Contains);
        set.ExceptWith(good);
        set.UnionWith(bad);
        if (repaired && bad.Count == 0) latched.Remove(key);
        return bad.Count > 0 && latched.Add(key);
    }

    public void Reset()
    {
        said.Clear();
        latched.Clear();
    }
}

/// <summary>Reads how many sounds a .scd file holds, so we never ask the game for one that is not there.</summary>
public static class Scd
{
    public static int SoundCount(byte[] data)
    {
        if (data.Length < 0x32 || data[0] != 'S' || data[1] != 'E' || data[2] != 'D' || data[3] != 'B') return 0;
        var header = BitConverter.ToUInt16(data, 0x0E);
        if (header + 2 > data.Length) return 0;
        return BitConverter.ToUInt16(data, header);
    }
}
