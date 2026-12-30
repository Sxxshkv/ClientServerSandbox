using System;
using Services.Network.LiteNetLibAdapter;

namespace Network.Common.DataTypes
{
    public sealed class ServerUnreachableException : Exception
    {
        public ServerUnreachableException(ServerAddress serverAddress)
        {
            Data["ServerAddress"] = serverAddress.ToString();
        }
    }
}
