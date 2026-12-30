using System;
using System.Collections;

namespace Services.Timer.Units
{
    public abstract class Base : IEnumerator
    {
        object IEnumerator.Current => _process.Current;

        IEnumerator _process;

        bool IEnumerator.MoveNext()
        {
            _process ??= Process();
            return _process.MoveNext();
        }

        void IEnumerator.Reset()
        {
            throw new NotImplementedException();
        }

        protected abstract IEnumerator Process();
    }
}
