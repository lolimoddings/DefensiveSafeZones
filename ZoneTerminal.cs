using System.Collections.Generic;
using Sandbox.ModAPI;
using Sandbox.ModAPI.Interfaces.Terminal;

namespace DefensiveSafeZones
{
    /// <summary>
    /// Takes the ten action checkboxes off the terminal of blocks the rule applies to. The terminal hands each getter
    /// a fresh copy of the block type's control list, so removing entries hides them for this block only; the shared
    /// control objects, their vanilla Visible/Enabled delegates and other mods' changes to them stay intact.
    /// Cosmetic only: programmable blocks and the admin menu still reach the values, which is why ZoneRule re-applies.
    /// </summary>
    internal static class ZoneTerminal
    {
        // Ids from MySafeZoneBlock.InitControlsStatic.
        private static readonly HashSet<string> ActionCheckboxes = new HashSet<string>
        {
            "SafeZoneDamageCb", "SafeZoneShootingCb", "SafeZoneDrillingCb", "SafeZoneWeldingCb", "SafeZoneGrindingCb",
            "SafeZoneBuildingCb", "SafeZoneBuildingProjectionCb", "SafeZoneVoxelHandCb", "SafeZoneLandingGearCb",
            "SafeZoneConvertToStationCb",
        };

        public static void HideActions(IMyTerminalBlock block, List<IMyTerminalControl> controls)
        {
            if (ZoneRule.AppliesTo(block))
                controls.RemoveAll(c => ActionCheckboxes.Contains(c.Id));
        }
    }
}
