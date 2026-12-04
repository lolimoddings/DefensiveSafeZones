using Sandbox.Game.Entities;
using Sandbox.ModAPI;
using SpaceEngineers.Game.ModAPI;
using VRage.Game.ObjectBuilders.Components;
using VRage.Utils;

namespace DefensiveSafeZones
{
    /// <summary>
    /// Safe zones raised by players' safe zone blocks keep two jobs: pushing out whoever is not on the whitelist,
    /// and stopping fire at the boundary. Shooting stays off, so nothing is fired across the boundary either way;
    /// every other action, damage included, is allowed, so the zone no longer shields anyone from their own
    /// mistakes. Zones without a block (admin, economy stations) and blocks owned by NPC factions keep vanilla rules.
    ///
    /// AllowedActions is not synced and every machine checks against its own copy (clients predict shooting,
    /// welding and building locally), so the rule runs everywhere instead of being pushed from the server.
    /// </summary>
    internal static class ZoneRule
    {
        private const MySafeZoneAction Allowed = MySafeZoneAction.All & ~MySafeZoneAction.Shooting;

        public static bool AppliesTo(IMyTerminalBlock block)
        {
            if (!(block is IMySafeZoneBlock))
                return false;
            // Encounter prefabs use the block as well; NPC factions keep what the prefab set. Factions are
            // replicated to every machine, so clients reach the same verdict as the server.
            var faction = MyAPIGateway.Session.Factions.TryGetPlayerFaction(block.OwnerId);
            return faction == null || !faction.IsEveryoneNpc();
        }

        public static void Enforce(MySafeZone zone)
        {
            if (zone == null || zone.SafeZoneBlockId == 0 || zone.AllowedActions == Allowed)
                return;
            // Null until the block's grid is loaded or streamed in; the sweep in ZoneSession retries.
            var block = MyAPIGateway.Entities.GetEntityById(zone.SafeZoneBlockId) as IMyTerminalBlock;
            if (block == null || !AppliesTo(block))
                return;
            if (MyAPIGateway.Session.IsServer)
                MyLog.Default.WriteLineAndConsole("[DefensiveSafeZones] " + block.CustomName + " (" + block.EntityId
                    + "): " + zone.AllowedActions + " -> " + Allowed);
            zone.AllowedActions = Allowed;
        }
    }
}
