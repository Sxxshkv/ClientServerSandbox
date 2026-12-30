using System;
using System.Collections.Generic;

namespace Utilities.Events
{
    public class EventWithException<TDelegate> : IEventWithException<TDelegate>
        where TDelegate : Delegate
    {
        class Subscription
        {
            public TDelegate action;
            public Action<Exception> onException;
            public bool toRemove;
        }

        readonly Action<Exception> _defaultExceptionHandler;
        readonly List<Subscription> _subscriptions = new List<Subscription>();
        bool _firing;

        public EventWithException(Action<Exception> defaultExceptionHandler)
        {
            _defaultExceptionHandler = defaultExceptionHandler;
        }

        public void Subscribe(TDelegate action, Action<Exception> onException = null)
        {
            _subscriptions.Add(
                new Subscription
                {
                    action = action,
                    onException = onException
                }
            );
        }

        public void Unsubscribe(TDelegate action)
        {
            int index = _subscriptions.FindIndex(s => s.action == action);

            if (index < 0)
            {
                throw new Exception("No subscription found");
            }

            if (_firing)
            {
                _subscriptions[index].toRemove = true;
            }
            else
            {
                _subscriptions.RemoveAt(index);
            }
        }

        public void Fire(Action<TDelegate> caller)
        {
            _firing = true;

            int subscriptionsCount = _subscriptions.Count;

            for (int i = 0; i < subscriptionsCount; i++)
            {
                if (_subscriptions[i].toRemove)
                {
                    continue;
                }

                try
                {
                    caller.Invoke(_subscriptions[i].action);
                }
                catch (Exception exception)
                {
                    try
                    {
                        if (_subscriptions[i].onException != null)
                        {
                            _subscriptions[i]
                               .onException
                               .Invoke(exception);
                        }
                        else
                        {
                            _defaultExceptionHandler?.Invoke(exception);
                        }
                    }
                    catch (Exception e)
                    {
                        try
                        {
                            _defaultExceptionHandler?.Invoke(e);
                        }
                        catch (Exception)
                        {
                            // ignored
                        }
                    }
                }
            }

            _subscriptions.RemoveAll(s => s.toRemove);

            _firing = false;
        }
    }
}
