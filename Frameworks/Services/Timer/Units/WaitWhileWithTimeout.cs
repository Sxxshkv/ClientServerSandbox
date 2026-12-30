using System;
using System.Collections;

namespace Services.Timer.Units
{
    class WaitWhileWithTimeout
        : Base,
          IWaitWhileWithTimeout
    {
        public bool done => IsDone();
        public bool timeout => IsTimeout();

        readonly Func<bool> _condition;
        readonly DateTime _timeoutFromNow;

        public WaitWhileWithTimeout(Func<bool> condition, TimeSpan timeout)
        {
            _condition = condition;
            _timeoutFromNow = DateTime.Now + timeout;
        }

        protected override IEnumerator Process()
        {
            while (!IsDone())
            {
                yield return null;
            }
        }

        bool IsDone()
        {
            return !IsCondition() || IsTimeout();
        }

        bool IsCondition()
        {
            return _condition();
        }

        bool IsTimeout()
        {
            return DateTime.Now >= _timeoutFromNow;
        }
    }
}
