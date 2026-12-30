using System;
using Common.Protocols.Connections.Players;

namespace Player
{
    public class DeinitContext
    {
        public IConnection.DisconnectCodes.Code code => _code;
        public Exception internalException => _internalException;

        readonly IConnection.DisconnectCodes.Code _code;
        readonly Exception _internalException;

        public DeinitContext(IConnection.DisconnectCodes.Code code)
        {
            _code = code;
        }

        public DeinitContext(Exception internalException)
        {
            _code = IConnection.DisconnectCodes.InternalError;
            _internalException = internalException;
        }
    }
}
