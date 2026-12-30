using System;

namespace Utilities.Events
{
    public interface IEventWithException<TDelegate>
        where TDelegate : Delegate
    {
        void Subscribe(TDelegate action, Action<Exception> onException = null);
        void Unsubscribe(TDelegate action);
    }
}
