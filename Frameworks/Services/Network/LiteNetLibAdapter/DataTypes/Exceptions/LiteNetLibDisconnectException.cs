using System;
using LiteNetLib;

namespace Services.Network.LiteNetLibAdapter
{
    public sealed class LiteNetLibDisconnectException : Exception
    {
        internal LiteNetLibDisconnectException(DisconnectInfo disconnectInfo)
        {
            Data["Reason"] = disconnectInfo.Reason;
            Data["SocketErrorCode"] = disconnectInfo.SocketErrorCode;
        }
    }
}
