using Network.Common;
using Network.Common.DataTypes;
using Utilities.Operation;

namespace Cluster.Protocols.Master.PlayersMaster
{
    public interface IConnection : IRpcConnectionProtocol<IConnection.IInitiator, IConnection.IAcceptor>
    {
        public class DisconnectCodes : BaseDisconnectCodes<DisconnectCodes>
        {
            public static readonly Code RoleStopped = 3;
        }

        public interface IAcceptor : IRpcConnectionAcceptor
        {
            void Connect(IRpcConnection connection, Host incomingConnectionsHost);
        }

        public interface IInitiator : IRpcConnectionInitiator
        {
            IConnectOperation Connect(Host incomingConnectionsHost);
        }
    }

    public interface IClient : IRpcProtocol<IClient.ISender, IClient.IReceiver>
    {
        public interface IReceiver : IRpcReceiver
        {
            void Start();
        }

        public interface ISender : IRpcSender
        {
            IOperation Start();
        }
    }
}
