using System;
using System.Collections.Generic;
using System.Linq;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.UI;

namespace Remember.Game;

/// <summary>Read-only look at the game state. Each alert yields (key, state); state null = nothing to say.</summary>
internal static unsafe class Detectors
{
    /// <param name="IsGear">Judged by <see cref="AlertTracker.Gear"/> instead of <see cref="AlertTracker.Event"/>.</param>
    public readonly record struct Alert(string Key, bool IsGear, List<string> Active, List<string> Cleared, string Text);

    private static readonly InventoryType[] Bags =
        { InventoryType.Inventory1, InventoryType.Inventory2, InventoryType.Inventory3, InventoryType.Inventory4 };

    /// <summary>Copies timers that are only loaded near the bell or inside the FC workshop.</summary>
    public static bool Cache(CharacterData data)
    {
        var changed = false;

        var retainers = RetainerManager.Instance();
        if (retainers != null && retainers->IsReady)
        {
            var now = new Dictionary<string, uint>();
            foreach (ref var r in retainers->Retainers)
                if (r.RetainerId != 0 && r.VentureId != 0 && r.VentureComplete != 0)
                    now[r.NameString] = r.VentureComplete;
            if (!Same(now, data.Retainers)) { data.Retainers = now; changed = true; }
        }

        var housing = HousingManager.Instance();
        if (housing != null && housing->WorkshopTerritory != null)
        {
            var now = new Dictionary<string, uint>();
            var loaded = false;
            foreach (ref var v in housing->WorkshopTerritory->Submersible.Data)
            {
                if (v.RankId == 0) continue;
                loaded = true;
                if (v.ReturnTime != 0) now[v.NameString] = v.ReturnTime;
            }

            foreach (ref var v in housing->WorkshopTerritory->Airship.Data)
            {
                if (v.RankId == 0) continue;
                loaded = true;
                if (v.ReturnTime != 0) now[v.NameString] = v.ReturnTime;
            }

            // The lists arrive a moment after zoning in; don't wipe known timers before that.
            if (loaded && !Same(now, data.Vessels)) { data.Vessels = now; changed = true; }
        }

        return changed;
    }

    private static bool Same(Dictionary<string, uint> a, Dictionary<string, uint> b)
        => a.Count == b.Count && a.All(p => b.TryGetValue(p.Key, out var v) && v == p.Value);

    public static List<Alert> Scan(Configuration config, CharacterData data)
    {
        var alerts = new List<Alert>();
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        void Add(string key, bool enabled, List<string> active, List<string>? cleared = null,
            string names = "", bool gear = false)
        {
            if (!enabled) { active = new(); cleared = null; }
            alerts.Add(new Alert(key, gear, active, cleared ?? new(), Loc.Thought(key, config.CustomTexts, names)));
        }

        // A condition that is either on or off; "cleared" lets it be said again.
        void Flag(string key, bool enabled, bool on, bool off)
            => Add(key, enabled, on ? new() { "on" } : new(), off ? new() { "on" } : null);

        // A timer: each new completion time is a new event.
        void Timer(string key, bool enabled, long time)
            => Add(key, enabled, time > 0 && time <= now ? new() { time.ToString() } : new());

        var inventory = InventoryManager.Instance();
        if (inventory != null)
        {
            var equipped = inventory->GetInventoryContainer(InventoryType.EquippedItems);
            if (equipped != null && equipped->IsLoaded)
            {
                List<string> damaged = new(), sound = new(), bonded = new(), unbonded = new();
                for (var i = 0; i < equipped->Size; i++)
                {
                    var item = equipped->GetInventorySlot(i);
                    if (item == null || item->ItemId == 0 || i == 13) continue; // 13 = soul crystal
                    var id = $"{i}:{item->ItemId}";
                    // Condition: 30000 = 100%.
                    var damage = 100 - (item->Condition / 300.0);
                    (damage >= config.GearDamagePercent ? damaged : sound).Add(id);
                    // Collectables share this field, but equipped gear never is one.
                    (item->SpiritbondOrCollectability >= 10000 ? bonded : unbonded).Add(id);
                }

                Add("gear", config.Gear, damaged, sound, gear: true);
                Add("spiritbond", config.Spiritbond, bonded, unbonded, gear: true);
            }

            var free = 0;
            var loaded = true;
            foreach (var type in Bags)
            {
                var bag = inventory->GetInventoryContainer(type);
                if (bag == null || !bag->IsLoaded) { loaded = false; break; }
                for (var i = 0; i < bag->Size; i++)
                    if (bag->GetInventorySlot(i)->ItemId == 0) free++;
            }

            // The gap between the two limits avoids repeating while hovering around one of them.
            if (loaded) Flag("inventory", config.Inventory, free <= 5, free >= 10);
        }

        var player = PlayerState.Instance();
        if (player != null && player->IsLoaded)
        {
            Timer("squadMission", config.SquadMission, player->SquadronMissionCompletionTimestamp);
            Timer("squadTraining", config.SquadTraining, player->SquadronTrainingCompletionTimestamp);

            var full = player->HasWeeklyBingoJournal && !player->IsWeeklyBingoExpired() &&
                       player->WeeklyBingoNumPlacedStickers >= 9;
            Flag("bingo", config.WondrousTails, full, !full);
        }

        var quests = QuestManager.Instance();
        if (quests != null)
            Flag("leves", config.Leves, quests->NumLeveAllowances >= 97, quests->NumLeveAllowances < 90);

        var ui = UIState.Instance();
        if (ui != null) Timer("map", config.TreasureMap, ui->GetNextMapAllowanceTimestamp());

        Done("retainer", config.Retainers, data.Retainers);
        Done("voyage", config.Voyages, data.Vessels);
        return alerts;

        void Done(string key, bool enabled, Dictionary<string, uint> timers)
        {
            var done = timers.Where(p => p.Value <= now).OrderBy(p => p.Key).ToList();
            Add(key, enabled, done.Select(p => $"{p.Key}:{p.Value}").ToList(),
                names: string.Join(", ", done.Select(p => p.Key)));
        }
    }
}
