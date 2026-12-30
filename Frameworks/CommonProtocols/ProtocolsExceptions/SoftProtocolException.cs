using Network.Common;

namespace Common.Protocols.Exceptions
{
    public abstract class SoftProtocolException : BaseProtocolException
    {
        protected SoftProtocolException()
            : base(string.Empty) { }

        protected SoftProtocolException(string message)
            : base(message) { }
    }
}
