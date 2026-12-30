using System;
using Utilities.Network;

namespace Network.Common.DataTypes
{
    public sealed class RpcInterruptedException : Exception
    {
        public RpcInterruptedException(uint methodNameHash)
            : base("RPC interrupted")
        {
            Data.Add("MethodName", NetworkHelpers.SafeGetMethodNameByHash(methodNameHash));
        }
    }

    public sealed class RpcResultAckInterruptedException : Exception
    {
        public RpcResultAckInterruptedException()
            : base("RPC result ack interrupted") { }
    }
}
