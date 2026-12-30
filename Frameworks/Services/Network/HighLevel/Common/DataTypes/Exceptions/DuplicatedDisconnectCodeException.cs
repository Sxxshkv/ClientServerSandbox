using System;

namespace Network.Common.DataTypes
{
    public sealed class DuplicatedDisconnectCodeException : Exception
    {
        public DuplicatedDisconnectCodeException(byte value)
        {
            Data["Value"] = value;
        }
    }
}
