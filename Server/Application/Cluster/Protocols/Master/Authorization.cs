using System.Collections;
using Network.Common;
using Network.Common.DataTypes;
using Utilities.Operation;

namespace Cluster.Protocols.Master.Authorization
{
    public interface IConnection : IRpcConnectionProtocol<IConnection.IInitiator, IConnection.IAcceptor>
    {
        public class DisconnectCodes : BaseDisconnectCodes<DisconnectCodes>
        {
            public static readonly Code RoleStopped = 3;
        }

        public interface IAcceptor : IRpcConnectionAcceptor
        {
            void Connect(IRpcConnection connection);
        }

        public interface IInitiator : IRpcConnectionInitiator
        {
            IConnectOperation Connect();
        }
    }

    public interface IClient : IRpcProtocol<IClient.ISender, IClient.IReceiver>
    {
        public interface IReceiver : IRpcReceiver
        {
            IEnumerator Start(Host playersMasterHost);
        }

        public interface ISender : IRpcSender
        {
            IOperation Start(Host playersMasterHost);
        }
    }
}
