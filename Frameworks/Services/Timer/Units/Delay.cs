using System;
using System.Collections;

namespace Services.Timer.Units
{
    class Delay
        : Base,
          IDelay
    {
        public bool finished => IsFinished();

        readonly DateTime _timeout;

        public Delay(TimeSpan duration)
        {
            _timeout = DateTime.Now + duration;
        }

        protected override IEnumerator Process()
        {
            while (!IsFinished())
            {
                yield return null;
            }
        }

        bool IsFinished()
        {
            return DateTime.Now >= _timeout;
        }
    }
}
