using System;

namespace Network.Server.DataTypes
{
    sealed class ConnectionHandlerNotFoundException : Exception
    {
        public ConnectionHandlerNotFoundException(uint connectMethodHash, uint[] connectionMethodHashes)
            : base("Connection handler not found")
        {
            Data["NotFoundHash"] = connectMethodHash;

            for (int i = 0; i < connectionMethodHashes.Length; i++)
            {
                Data[$"ConnectHash_{i}"] = connectionMethodHashes[i];
            }
        }
    }
}
