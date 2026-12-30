using System;

namespace Services.Network.LiteNetLibAdapter
{
    public sealed class ForbiddenTransitionException : Exception
    {
        internal ForbiddenTransitionException(ClientState from, ClientState to)
        {
            Data["From"] = from;
            Data["To"] = to;
        }
    }
}
