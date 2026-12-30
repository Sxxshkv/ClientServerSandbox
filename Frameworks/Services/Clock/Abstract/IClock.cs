using System;
using Utilities.Events;

namespace Services.Clock
{
    public interface IClock
    {
        IEventWithException<Action> onTick { get; }
    }
}
