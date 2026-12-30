using Network.Common;
using Network.Common.DataTypes;
using Utilities.Operation;

namespace Cluster.Protocols.PlayersMaster.Players
{
    public class ConsumerNotFoundException : BaseProtocolException { }

    public interface IConnection : IRpcConnectionProtocol<IConnection.IInitiator, IConnection.IAcceptor>
    {
        public class DisconnectCodes : BaseDisconnectCodes<DisconnectCodes>
        {
            public static readonly Code RoleStopped = 3;
        }

        public interface IAcceptor : IRpcConnectionAcceptor
        {
            void Connect(IRpcConnection connection, string workerId, Host incomingConnectionsHost, int cpuLoad);
        }

        public interface IInitiator : IRpcConnectionInitiator
        {
            IConnectOperation Connect(string workerId, Host incomingConnectionsHost, int cpuLoad);
        }
    }

    public interface IClient : IRpcProtocol<IClient.ISender, IClient.IReceiver>
    {
        public interface IReceiver : IRpcReceiver
        {
            void AllocatePlayer(long playerId, string sessionToken);
        }

        public interface ISender : IRpcSender
        {
            IOperation AllocatePlayer(long playerId, string sessionToken);
        }
    }

    public interface IServer : IRpcProtocol<IServer.ISender, IServer.IReceiver>
    {
        public interface IReceiver : IRpcReceiver
        {
            void ConsumersRemoved(string[] sessionTokens);
            void ConsumerRemoved(string sessionToken);
        }

        public interface ISender : IRpcSender
        {
            IOperation ConsumersRemoved(string[] sessionTokens);
            IOperation ConsumerRemoved(string sessionToken);
        }
    }
}
