using System;
using System.Collections.Generic;
using System.Linq;
using Utilities.Events;

namespace Utilities.StateMachine
{
    public class StateMachine<TState> : IStateMachine<TState>
        where TState : Enum
    {
        public IEventWithException<Action<TState>> onStateChanged => _onStateChanged;

        public TState state => _state;

        readonly IReadOnlyCollection<(TState, TState)> _allowedTransitions;
        readonly EventWithException<Action<TState>> _onStateChanged;
        TState _state;

        public StateMachine(TState initialState, IReadOnlyCollection<(TState, TState)> allowedTransitions)
        {
            _state = initialState;
            _allowedTransitions = allowedTransitions;
            _onStateChanged = new EventWithException<Action<TState>>(e => throw e);
        }

        public void SetState(TState newState)
        {
            if (!_allowedTransitions.Contains((_state, newState))
             || EqualityComparer<TState>.Default.Equals(_state, newState))
            {
                throw new ForbiddenTransitionException<TState>(_state, newState);
            }

            _state = newState;
            _onStateChanged.Fire(action => action(newState));
        }
    }
}
