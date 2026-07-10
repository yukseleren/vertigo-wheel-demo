using UnityEngine;
using WheelGame.Core;

namespace WheelGame.Gameplay.States
{
    /// <summary>
    /// Banks the won slice into the run inventory (logic first, truthfully),
    /// plays the fly-to-panel effect, then advances to the next zone.
    /// </summary>
    public sealed class RewardState : IGameState
    {
        private readonly GameContext _context;
        private readonly GameStateMachine _machine;

        public RewardState(GameContext context, GameStateMachine machine)
        {
            _context = context;
            _machine = machine;
        }

        public void Enter()
        {
            ResolvedSlice slice = _context.CurrentWheel.Slices[_context.LastResultIndex];

            // Defensive: designers can author zero-amount or empty slices in the
            // editor; never let bad data soft-lock the state machine.
            if (slice.Definition != null && slice.Amount > 0)
            {
                _context.Session.Inventory.Add(slice.Definition, slice.Amount);
            }
            else
            {
                Debug.LogWarning(
                    "[WheelGame] Winning slice has no valid reward (check the WheelConfig slice list); skipping grant.");
            }

            _context.Views.Flyer.Fly(
                slice.Definition != null ? slice.Definition.Icon : null,
                _context.Views.Wheel.IndicatorWorldPosition,
                _context.Views.Rewards.FlyTarget,
                HandleRewardLanded);
        }

        public void Exit() { }

        private void HandleRewardLanded()
        {
            _context.Session.AdvanceZone();
            _machine.ChangeState<SetupZoneState>();
        }
    }
}
