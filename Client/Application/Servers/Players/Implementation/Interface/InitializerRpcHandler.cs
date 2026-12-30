using System;
using Common.Protocols.Player.ClientInitializer;
using Network.Common;
using Services.Processes;

namespace Client.Servers.Players.Interface
{
    class InitializerRpcHandler
        : BaseRpcHandler<IClient>,
          IClient.IReceiver
    {
        readonly Action<ServerContext> _onInitializeRpcCalled;

        public InitializerRpcHandler(SerialProcessor processor, Action<ServerContext> onInitializeRpcCalled)
            : base(processor)
        {
            _onInitializeRpcCalled = onInitializeRpcCalled;
        }

        void IClient.IReceiver.Initialize(ServerContext serverContext)
        {
            _onInitializeRpcCalled(serverContext);
        }
    }
}
