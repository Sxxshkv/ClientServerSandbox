using System;

namespace Utilities.StateMachine
{
    sealed class ForbiddenTransitionException<TState> : Exception
        where TState : Enum
    {
        public ForbiddenTransitionException(TState from, TState to)
            : base("Forbidden transition")
        {
            Data.Add("From", from);
            Data.Add("To", to);
        }
    }
}
