using System;
using LiteNetLib;

namespace Services.Network.LiteNetLibAdapter
{
    public sealed class WrongUnderlyingClientStateException : Exception
    {
        internal WrongUnderlyingClientStateException(ConnectionState state)
            : base("Wrong underlying client state")
        {
            Data["State"] = state;
        }
    }
}
