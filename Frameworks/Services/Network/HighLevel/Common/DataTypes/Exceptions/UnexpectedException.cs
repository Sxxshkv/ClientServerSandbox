using System;

namespace Network.Common.DataTypes
{
    public sealed class UnexpectedException : BaseProtocolException
    {
        public UnexpectedException(Exception exception)
            : base($"{exception.Message}") { }
    }
}
