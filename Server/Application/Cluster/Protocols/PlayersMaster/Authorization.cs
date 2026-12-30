using System.Collections;
using Network.Common;
using Network.Common.DataTypes;
using Utilities.Operation;

namespace Cluster.Protocols.PlayersMaster.Authorization
{
    public class PlayerServerInfo
    {
        public Host host;
        public string sessionToken;
    }

    public class PlayerLockedException : BaseProtocolException { }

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

    public interface IServer : IRpcProtocol<IServer.ISender, IServer.IReceiver>
    {
        public interface IReceiver : IRpcReceiver
        {
            IEnumerator AllocatePlayer(RpcResult<PlayerServerInfo> rpcResult, long playerId);
        }

        public interface ISender : IRpcSender
        {
            IOperation<PlayerServerInfo> AllocatePlayer(long playerId);
        }
    }
}
