using WheelGame.Core;

namespace WheelGame.Gameplay.States
{
    /// <summary>
    /// Waits for player input. Spinning is always allowed; leaving only while the
    /// zone is safe/super (per brief) and there is something to collect.
    /// </summary>
    public sealed class IdleState : IGameState
    {
        private readonly GameContext _context;
        private readonly GameStateMachine _machine;

        public IdleState(GameContext context, GameStateMachine machine)
        {
            _context = context;
            _machine = machine;
        }

        public void Enter()
        {
            bool canLeave = _context.Rules.CanLeave(_context.CurrentWheel.Kind)
                            && !_context.Session.Inventory.IsEmpty;

            _context.Views.Wheel.SetSpinInteractable(true);
            _context.Views.Actions.SetLeaveAvailable(canLeave);

            _context.Views.Wheel.SpinClicked += HandleSpin;
            _context.Views.Actions.LeaveClicked += HandleLeave;
        }

        public void Exit()
        {
            _context.Views.Wheel.SpinClicked -= HandleSpin;
            _context.Views.Actions.LeaveClicked -= HandleLeave;

            _context.Views.Wheel.SetSpinInteractable(false);
            _context.Views.Actions.SetLeaveAvailable(false);
        }

        private void HandleSpin() => _machine.ChangeState<SpinState>();

        private void HandleLeave() => _machine.ChangeState<CashOutState>();
    }
}
