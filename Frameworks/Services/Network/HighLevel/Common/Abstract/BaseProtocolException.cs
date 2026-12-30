using System;
using Network.Common.Extensions;

namespace Network.Common
{
    public abstract class BaseProtocolException : Exception
    {
        protected BaseProtocolException()
            : base(string.Empty) { }

        protected BaseProtocolException(string message)
            : base(message) { }

        protected BaseProtocolException(string message, Exception inner)
            : base(message, inner.ToProtocolException()) { }
    }
}
