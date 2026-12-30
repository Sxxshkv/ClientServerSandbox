using System;
using Utilities.Network;

namespace Network.Common.DataTypes
{
    public sealed class RpcResultTimeoutException : Exception
    {
        internal RpcResultTimeoutException(uint methodNameHash)
            : base("Result waiting time out")
        {
            Data.Add("MethodName", NetworkHelpers.SafeGetMethodNameByHash(methodNameHash));
        }
    }

    public sealed class RpcResultAckTimeoutException : Exception
    {
        internal RpcResultAckTimeoutException()
            : base("Result ack waiting time out") { }
    }
}
