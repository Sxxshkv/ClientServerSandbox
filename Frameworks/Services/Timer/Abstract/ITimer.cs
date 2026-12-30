using System;
using System.Collections;

namespace Services.Timer
{
    public interface ITimer
    {
        TimeSpan timestamp { get; }
        IEnumerator WaitWhileWithTimeout(Func<bool> condition, TimeSpan timeout);
        IEnumerator Delay(TimeSpan delay);
    }
}
