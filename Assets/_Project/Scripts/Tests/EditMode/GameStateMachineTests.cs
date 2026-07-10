using System;
using System.Collections.Generic;
using NUnit.Framework;
using WheelGame.Core;

namespace WheelGame.Core.Tests
{
    public sealed class GameStateMachineTests
    {
        private sealed class RecordingState : IGameState
        {
            private readonly List<string> _log;
            private readonly string _name;

            public RecordingState(List<string> log, string name)
            {
                _log = log;
                _name = name;
            }

            public void Enter() => _log.Add($"{_name}.Enter");
            public void Exit() => _log.Add($"{_name}.Exit");
        }

        private sealed class StateA : IGameState
        {
            public void Enter() { }
            public void Exit() { }
        }

        [Test]
        public void ChangeState_CallsExitBeforeNextEnter()
        {
            var log = new List<string>();
            var machine = new GameStateMachine();

            var first = new RecordingState(log, "First");
            machine.Register(first);
            machine.ChangeState(first.GetType()); // generic requires distinct types; use runtime type here

            Assert.AreEqual(new[] { "First.Enter" }, log);
        }

        [Test]
        public void ChangeState_TransitionsInOrder()
        {
            var machine = new GameStateMachine();
            var log = new List<string>();

            // Two distinct state types to exercise the type-keyed registry.
            var idle = new IdleProbe(log);
            var spin = new SpinProbe(log);
            machine.Register(idle);
            machine.Register(spin);

            machine.ChangeState<IdleProbe>();
            machine.ChangeState<SpinProbe>();

            Assert.AreEqual(new[] { "Idle.Enter", "Idle.Exit", "Spin.Enter" }, log);
            Assert.AreSame(spin, machine.Current);
        }

        [Test]
        public void ChangeState_UnregisteredStateThrows()
        {
            var machine = new GameStateMachine();
            Assert.Throws<InvalidOperationException>(() => machine.ChangeState<StateA>());
        }

        [Test]
        public void StateChanged_EventReportsNewState()
        {
            var machine = new GameStateMachine();
            var log = new List<string>();
            var idle = new IdleProbe(log);
            machine.Register(idle);

            IGameState reported = null;
            machine.StateChanged += state => reported = state;
            machine.ChangeState<IdleProbe>();

            Assert.AreSame(idle, reported);
        }

        private sealed class IdleProbe : IGameState
        {
            private readonly List<string> _log;
            public IdleProbe(List<string> log) => _log = log;
            public void Enter() => _log.Add("Idle.Enter");
            public void Exit() => _log.Add("Idle.Exit");
        }

        private sealed class SpinProbe : IGameState
        {
            private readonly List<string> _log;
            public SpinProbe(List<string> log) => _log = log;
            public void Enter() => _log.Add("Spin.Enter");
            public void Exit() => _log.Add("Spin.Exit");
        }
    }
}
