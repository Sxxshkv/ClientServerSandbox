using System;
using System.Collections.Generic;
using Network.Common;
using Network.Common.DataTypes;

namespace Common.Protocols.Connections.Players
{
    public class ClusterNotInitializedException : BaseProtocolException { }

    public class SessionTokenNotFoundException : BaseProtocolException
    {
        public SessionTokenNotFoundException()
            : base("Session token not found") { }
    }

    //
    // Interfaces
    //

    public interface IConnection : IRpcConnectionProtocol<IConnection.IInitiator, IConnection.IAcceptor>
    {
        public class DisconnectCodes : BaseDisconnectCodes<DisconnectCodes>
        {
            public abstract class BaseDisconnectException : Exception { }
            public class NoErrorDisconnectException : BaseDisconnectException { }
            public class ServerShutdownDisconnectException : BaseDisconnectException { }
            public class InternalErrorDisconnectException : BaseDisconnectException { }
            public class UnbindExternalAuthDisconnectException : BaseDisconnectException { }

            public static readonly Code UnbindExternalAuth = 3;

            public static Dictionary<byte, BaseDisconnectException> Map = new()
            {
                { NoError, new NoErrorDisconnectException() },
                { ServerShutdown, new ServerShutdownDisconnectException() },
                { InternalError, new InternalErrorDisconnectException() },
                { UnbindExternalAuth, new UnbindExternalAuthDisconnectException() }
            };
        }

        public interface IAcceptor : IRpcConnectionAcceptor
        {
            void Connect(IRpcConnection connection, string sessionToken);
        }

        public interface IInitiator : IRpcConnectionInitiator
        {
            IConnectOperation Connect(string sessionToken);
        }
    }
}
