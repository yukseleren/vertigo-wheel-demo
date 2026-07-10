using System.Collections.Generic;
using WheelGame.Core;

namespace WheelGame.Gameplay.States
{
    /// <summary>
    /// Player chose to leave at a risk-free zone: show what was collected, bank
    /// gold-type rewards into the persistent wallet, and restart the run.
    /// </summary>
    public sealed class CashOutState : IGameState
    {
        private readonly GameContext _context;
        private readonly GameStateMachine _machine;
        private IReadOnlyList<RewardStack> _collected;
        private bool _resolving;

        public CashOutState(GameContext context, GameStateMachine machine)
        {
            _context = context;
            _machine = machine;
        }

        public void Enter()
        {
            _resolving = false;
            _collected = _context.Session.Inventory.Snapshot();

            _context.Views.CashOutPopup.CollectClicked += HandleCollect;
            _context.Views.CashOutPopup.Render(_collected);
            _context.Views.CashOutPopup.Show();
        }

        public void Exit()
        {
            _context.Views.CashOutPopup.CollectClicked -= HandleCollect;
        }

        private void HandleCollect()
        {
            if (_resolving)
                return;
            _resolving = true;

            foreach (RewardStack stack in _collected)
            {
                if (stack.Definition == _context.Config.GoldReward)
                    _context.Wallet.Add(stack.Amount);
            }

            _context.Views.CashOutPopup.Hide(() =>
            {
                _context.Session.ResetRun();
                _machine.ChangeState<SetupZoneState>();
            });
        }
    }
}
