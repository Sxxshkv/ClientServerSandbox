using System;
using Utilities.Events;

namespace Utilities.StateMachine
{
    public interface IStateMachine<TState>
        where TState : Enum
    {
        IEventWithException<Action<TState>> onStateChanged { get; }
        TState state { get; }
    }
}
