using System;
using Services.Network.LiteNetLibAdapter;

namespace Network.Common.DataTypes
{
    sealed class InvalidClientStateException : Exception
    {
        public InvalidClientStateException(ClientState state)
            : base($"Invalid {nameof(IClient)} state")
        {
            Data["State"] = state;
        }
    }
}
