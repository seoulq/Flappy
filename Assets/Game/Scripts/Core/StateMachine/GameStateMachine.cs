using System;
using System.Collections.Generic;

namespace FlappyBird.Core.StateMachine
{
    public class GameStateMachine
    {
        private readonly Dictionary<Type, IGameState> _states = new();
        private IGameState _currentState;

        public GameStateMachine(List<IGameState> states)
        {
            foreach (var state in states)
                _states[state.GetType()] = state;
        }

        public void Enter<TState>() where TState : IGameState
        {
            _currentState?.Exit();
            _currentState = _states[typeof(TState)];
            _currentState.Enter();
        }
    }
}