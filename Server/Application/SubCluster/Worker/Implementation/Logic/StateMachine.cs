using System;
using System.Collections.Generic;
using System.Linq;

namespace SubCluster.Worker.Logic
{
    class StateMachine<TState>
        where TState : Enum
    {
        public event Action onStateChanged;

        public TState currentState => _currentState;

        readonly Dictionary<TState, TState[]> _statesGraph;
        TState _currentState;

        public StateMachine(Dictionary<TState, TState[]> statesGraph, TState initialState)
        {
            _statesGraph = statesGraph;
            _currentState = initialState;
        }

        public void SetState(TState newState)
        {
            ValidateTransition(newState);

            _currentState = newState;

            onStateChanged?.Invoke();
        }

        void ValidateTransition(TState newState)
        {
            if (!_statesGraph.TryGetValue(_currentState, out TState[] availableStates)
             || !availableStates.Any(s => EqualityComparer<TState>.Default.Equals(newState, s)))
            {
                throw new WrongStatesTransitionException(_currentState.ToString(), newState.ToString());
            }
        }
    }

    sealed class WrongStatesTransitionException : Exception
    {
        public WrongStatesTransitionException(string from, string to)
            : base("Wrong consumer state")
        {
            Data["From"] = from;
            Data["To"] = to;
        }
    }
}
