using System;
using System.Collections.Generic;

namespace WheelGame.Core
{
    /// <summary>
    /// Minimal type-keyed state machine. States are registered once and re-entered
    /// freely (Setup -> Idle -> Spin -> Reward -> Setup -> ...).
    /// </summary>
    public sealed class GameStateMachine
    {
        private readonly Dictionary<Type, IGameState> _states = new Dictionary<Type, IGameState>();

        public IGameState Current { get; private set; }

        public event Action<IGameState> StateChanged;

        public void Register(IGameState state)
        {
            if (state == null)
                throw new ArgumentNullException(nameof(state));
            _states[state.GetType()] = state;
        }

        public void ChangeState<TState>() where TState : IGameState => ChangeState(typeof(TState));

        public void ChangeState(Type stateType)
        {
            if (!_states.TryGetValue(stateType, out IGameState next))
                throw new InvalidOperationException($"State '{stateType.Name}' was never registered.");

            Current?.Exit();
            Current = next;
            // Notify before Enter so nested transitions (Setup -> Idle inside
            // Setup.Enter) still report every state in chronological order.
            StateChanged?.Invoke(next);
            next.Enter();
        }
    }
}
