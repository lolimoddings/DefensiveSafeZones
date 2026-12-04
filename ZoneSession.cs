using Sandbox.Game.Entities;
using Sandbox.ModAPI;
using VRage.Game.Components;
using VRage.ModAPI;

namespace DefensiveSafeZones
{
    /// <summary>
    /// Events apply the rule the moment a zone changes; the sweep covers what they cannot see.
    /// - OnSafeZoneUpdated fires after every settings change has been applied: terminal, admin menu, radius,
    ///   re-activation from saved settings. On clients it also fires for the change the server forwards verbatim
    ///   from the player who made it, checkboxes included.
    /// - OnEntityAdd covers creation, world load and replication. Not OnAddSafeZone: MySafeZone.Init raises it
    ///   before SafeZoneBlockId is assigned.
    /// - The sweep covers zones whose block was not loaded yet when those fired.
    /// </summary>
    [MySessionComponentDescriptor(MyUpdateOrder.BeforeSimulation)]
    public sealed class ZoneSession : MySessionComponentBase
    {
        private const int SweepInterval = 100;                  // frames; there are only a handful of zones

        private int _tick;

        public override void LoadData()
        {
            MySessionComponentSafeZones.OnSafeZoneUpdated += ZoneRule.Enforce;
            MyAPIGateway.Entities.OnEntityAdd += OnEntityAdd;
            MyAPIGateway.TerminalControls.CustomControlGetter += ZoneTerminal.HideActions;
        }

        protected override void UnloadData()
        {
            // A static event the game never clears; a stale handler would outlive the session.
            MySessionComponentSafeZones.OnSafeZoneUpdated -= ZoneRule.Enforce;
            MyAPIGateway.Entities.OnEntityAdd -= OnEntityAdd;
            MyAPIGateway.TerminalControls.CustomControlGetter -= ZoneTerminal.HideActions;
        }

        public override void BeforeStart()
        {
            Sweep();
        }

        public override void UpdateBeforeSimulation()
        {
            if (++_tick % SweepInterval == 0)
                Sweep();
        }

        private static void Sweep()
        {
            foreach (var zone in MySessionComponentSafeZones.SafeZones)
                ZoneRule.Enforce(zone);
        }

        private static void OnEntityAdd(IMyEntity entity)
        {
            ZoneRule.Enforce(entity as MySafeZone);
        }
    }
}
