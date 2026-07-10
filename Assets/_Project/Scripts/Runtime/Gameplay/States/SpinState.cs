using System.Collections.Generic;
using WheelGame.Core;

namespace WheelGame.Gameplay.States
{
    /// <summary>
    /// Decides the outcome up front (weighted random), then plays the wheel
    /// animation toward it. The view is deterministic; all chance lives here.
    /// </summary>
    public sealed class SpinState : IGameState
    {
        private readonly GameContext _context;
        private readonly GameStateMachine _machine;

        public SpinState(GameContext context, GameStateMachine machine)
        {
            _context = context;
            _machine = machine;
        }

        public void Enter()
        {
            IReadOnlyList<ResolvedSlice> slices = _context.CurrentWheel.Slices;

            var weights = new float[slices.Count];
            for (int i = 0; i < slices.Count; i++)
                weights[i] = slices[i].Weight;

            int resultIndex = _context.Selector.SelectIndex(weights);
            _context.LastResultIndex = resultIndex;

            // The view owns the geometric clamp; this state only supplies the roll.
            float jitter = _context.Random.Range(
                -_context.Config.SliceJitterDegrees,
                _context.Config.SliceJitterDegrees);

            _context.Views.Wheel.PlaySpin(
                resultIndex,
                jitter,
                _context.Config.SpinDuration,
                _context.Config.SpinFullRotations,
                HandleSpinFinished);
        }

        public void Exit() { }

        private void HandleSpinFinished()
        {
            ResolvedSlice result = _context.CurrentWheel.Slices[_context.LastResultIndex];
            if (result.IsBomb)
                _machine.ChangeState<BombState>();
            else
                _machine.ChangeState<RewardState>();
        }
    }
}
