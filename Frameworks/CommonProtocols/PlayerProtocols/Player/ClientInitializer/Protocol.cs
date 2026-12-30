using Network.Common;
using Utilities.Operation;

namespace Common.Protocols.Player.ClientInitializer
{
    public class ServerContext
    {
        public PlayerProtocols.Player.Messenger.ServerContext messanger;
    }

    //
    // Interfaces
    //

    public interface IClient : IRpcProtocol<IClient.ISender, IClient.IReceiver>
    {
        public interface IReceiver : IRpcReceiver
        {
            void Initialize(ServerContext serverContext);
        }

        public interface ISender : IRpcSender
        {
            IOperation Initialize(ServerContext serverContext);
        }
    }
}
