using System;

namespace Network.Common.Calls
{
    abstract class BaseCallHandler
    {
        public TimeSpan timestamp => _timestamp;
        public uint methodHash => _methodHash;
        public object[] args => _args;

        readonly TimeSpan _timestamp;
        readonly uint _methodHash;
        readonly object[] _args;

        protected BaseCallHandler(TimeSpan timestamp, uint methodHash, object[] args)
        {
            _timestamp = timestamp;
            _methodHash = methodHash;
            _args = args;
        }

        public abstract void SetResult(object result);
        public abstract void SetException(Exception exception);
    }
}
