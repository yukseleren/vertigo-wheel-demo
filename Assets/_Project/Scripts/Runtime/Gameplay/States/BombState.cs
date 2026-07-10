using WheelGame.Core;

namespace WheelGame.Gameplay.States
{
    /// <summary>
    /// Bomb landed: shake, then offer the choice — give up (lose everything,
    /// restart at zone 1) or pay gold to revive and continue from the next zone.
    /// </summary>
    public sealed class BombState : IGameState
    {
        private readonly GameContext _context;
        private readonly GameStateMachine _machine;
        private bool _resolving;

        public BombState(GameContext context, GameStateMachine machine)
        {
            _context = context;
            _machine = machine;
        }

        public void Enter()
        {
            _resolving = false;

            _context.Views.BombPopup.GiveUpClicked += HandleGiveUp;
            _context.Views.BombPopup.ReviveClicked += HandleRevive;

            _context.Views.Wheel.PlayBombShake(ShowPopup);
        }

        public void Exit()
        {
            _context.Views.BombPopup.GiveUpClicked -= HandleGiveUp;
            _context.Views.BombPopup.ReviveClicked -= HandleRevive;
        }

        private void ShowPopup()
        {
            _context.Views.BombPopup.Setup(
                _context.Config.ReviveCostGold,
                _context.Wallet.CanAfford(_context.Config.ReviveCostGold));
            _context.Views.BombPopup.Show();
        }

        private void HandleGiveUp()
        {
            if (_resolving)
                return;
            _resolving = true;

            _context.Views.BombPopup.Hide(() =>
            {
                _context.Session.ResetRun();
                _machine.ChangeState<SetupZoneState>();
            });
        }

        private void HandleRevive()
        {
            if (_resolving)
                return;

            if (!_context.Wallet.TrySpend(_context.Config.ReviveCostGold))
            {
                // Race safety: balance may have been insufficient after all.
                _context.Views.BombPopup.Setup(_context.Config.ReviveCostGold, false);
                return;
            }

            _resolving = true;
            _context.Views.BombPopup.Hide(() =>
            {
                _context.Session.AdvanceZone();
                _machine.ChangeState<SetupZoneState>();
            });
        }
    }
}
