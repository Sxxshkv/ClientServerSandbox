using System;
using System.Collections.Generic;
using Utilities.Events;

namespace Utilities.StateMachine
{
    public class StateMachineProxy<TInternalState, TExternalState> : IStateMachine<TExternalState>
        where TInternalState : Enum
        where TExternalState : Enum
    {
        public IEventWithException<Action<TExternalState>> onStateChanged => _onStateChanged;
        public TExternalState state => _state;

        readonly IReadOnlyDictionary<TInternalState, TExternalState> _statesMap;
        readonly EventWithException<Action<TExternalState>> _onStateChanged;
        TExternalState _state;

        public StateMachineProxy(IStateMachine<TInternalState> internalConnectionStateMachine,
            IReadOnlyDictionary<TInternalState, TExternalState> statesMap)
        {
            _statesMap = statesMap;
            _state = _statesMap[internalConnectionStateMachine.state];
            _onStateChanged = new EventWithException<Action<TExternalState>>(e => throw e);

            internalConnectionStateMachine.onStateChanged.Subscribe(OnInternalStateChanged);
        }

        void OnInternalStateChanged(TInternalState internalClientState)
        {
            TExternalState newState = _statesMap[internalClientState];

            if (!EqualityComparer<TExternalState>.Default.Equals(_state, newState))
            {
                _state = newState;
                _onStateChanged.Fire(action => action(newState));
            }
        }
    }
}
