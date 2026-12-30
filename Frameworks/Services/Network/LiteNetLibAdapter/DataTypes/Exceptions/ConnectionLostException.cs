using System;

namespace Services.Network.LiteNetLibAdapter
{
    public sealed class ConnectionLostException : Exception
    {
        public ConnectionLostException(string details)
        {
            Data.Add("Details", details);
        }
    }
}
