using System;
using System.Net.Sockets;

namespace Services.Network.LiteNetLibAdapter
{
    public sealed class SocketException : Exception
    {
        public int errorCode => _errorCode;

        readonly int _errorCode;

        internal SocketException(SocketError socketError)
            : base($"Socket error: {socketError}")
        {
            _errorCode = (int)socketError;
        }
    }
}
