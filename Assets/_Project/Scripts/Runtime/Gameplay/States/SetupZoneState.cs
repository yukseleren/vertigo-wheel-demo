using WheelGame.Core;
using WheelGame.Core.Data;

namespace WheelGame.Gameplay.States
{
    /// <summary>
    /// Prepares the current zone: classifies it, resolves the matching wheel's
    /// content for this zone index, pushes everything to the views, then idles.
    /// </summary>
    public sealed class SetupZoneState : IGameState
    {
        private readonly GameContext _context;
        private readonly GameStateMachine _machine;

        public SetupZoneState(GameContext context, GameStateMachine machine)
        {
            _context = context;
            _machine = machine;
        }

        public void Enter()
        {
            int zone = _context.Session.ZoneIndex;
            ZoneKind kind = _context.Rules.KindOf(zone);
            WheelConfig wheelConfig = _context.Config.WheelFor(kind);

            _context.CurrentWheel = new WheelSnapshot(
                wheelConfig,
                kind,
                _context.Resolver.Resolve(wheelConfig, zone));

            _context.Views.Wheel.SetStyle(wheelConfig);
            _context.Views.Wheel.SetSlices(_context.CurrentWheel.Slices);
            _context.Views.Zones.Render(zone, _context.Rules.KindOf);

            _machine.ChangeState<IdleState>();
        }

        public void Exit() { }
    }
}
