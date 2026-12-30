using System;

namespace Utilities.Operation
{
    public class AsyncResult<T> : IAsyncResult<T>
    {
        T _value;
        bool _hasValue;

        public T Get()
        {
            if (!_hasValue)
            {
                throw new Exception("Attempt to get unset value");
            }

            return _value;
        }

        public void Set(T value)
        {
            if (_hasValue)
            {
                throw new Exception("Attempt to set value twice");
            }

            _value = value;
            _hasValue = true;
        }
    }
}
