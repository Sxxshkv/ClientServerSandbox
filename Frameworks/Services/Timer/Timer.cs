using System;
using System.Collections;

namespace Services.Timer
{
    public class Timer : ITimer
    {
        public TimeSpan timestamp => GetSessionTime();

        readonly DateTime _initTime;

        public Timer()
        {
            _initTime = DateTime.Now;
        }

        TimeSpan GetSessionTime()
        {
            return DateTime.Now - _initTime;
        }

        public IEnumerator WaitWhileWithTimeout(Func<bool> condition, TimeSpan timeout)
        {
            yield return new Units.WaitWhileWithTimeout(condition, timeout);
        }

        public IEnumerator Delay(TimeSpan delay)
        {
            yield return new Units.Delay(delay);
        }
    }
}
