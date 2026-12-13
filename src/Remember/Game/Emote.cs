using System;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Game;
using Dalamud.Game.ClientState.Conditions;
using FFXIVClientStructs.FFXIV.Client.Game.Control;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using Lumina.Excel.Sheets;

namespace Remember.Game;

internal static unsafe class Emotes
{
    private static readonly Dictionary<string, ushort> Ids = new();

    /// <param name="command">The English command, e.g. "/think".</param>
    /// <returns>False when the emote was not performed.</returns>
    public static bool Perform(string command)
    {
        try
        {
            var c = Service.Condition;
            // Skip when an emote would interrupt what the player is doing.
            if (c[ConditionFlag.InCombat] || c[ConditionFlag.Mounted] || c[ConditionFlag.Casting] ||
                c[ConditionFlag.Crafting] || c[ConditionFlag.Gathering] || c[ConditionFlag.Fishing] ||
                c[ConditionFlag.Performing] || c[ConditionFlag.Occupied] || c[ConditionFlag.Occupied30] ||
                c[ConditionFlag.OccupiedInEvent] || c[ConditionFlag.OccupiedInQuestEvent] ||
                c[ConditionFlag.OccupiedSummoningBell] || c[ConditionFlag.InFlight] || c[ConditionFlag.Swimming])
                return false;

            if (!Ids.TryGetValue(command, out var id))
                Ids[command] = id = (ushort)Service.Data.GetExcelSheet<Emote>(ClientLanguage.English)
                    .FirstOrDefault(e => e.TextCommand.ValueNullable?.Command.ExtractText() == command).RowId;

            var manager = EmoteManager.Instance();
            var agent = AgentEmote.Instance();
            if (id == 0 || manager == null || agent == null || !manager->CanExecuteEmote(id)) return false;

            var options = new EmoteController.PlayEmoteOption { TargetId = 0xE0000000, Flags = 1 }; // no chat line
            agent->ExecuteEmote(id, &options, false, false);
            return true;
        }
        catch (Exception e)
        {
            Service.Log.Error(e, $"Could not perform {command}");
            return false;
        }
    }
}
