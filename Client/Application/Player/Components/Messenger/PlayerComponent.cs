using Network.Common;
using PlayerProtocols.Player.Messenger;
using Services.DI;
using Services.Processes;

namespace Client.Player.Messenger
{
    public class PlayerComponent
    {
        public IModel model => _model;
        public IController controller => _controller;

        readonly Interface.Model _model;
        readonly Interface.Controller _controller;

        public PlayerComponent(IContainer playerDiContainer, ServerContext serverContext)
        {
            var repository = new Data.Repository(serverContext.initialMessages);

            var playerRpcConnection = playerDiContainer.Resolve<IRpcConnection>();
            var serverRpcSender = playerRpcConnection.GetSender<IServer.ISender>();
            var controller = new Interface.Controller(repository, serverRpcSender);

            var model = new Interface.Model(repository);
            var rpcsProcessor = playerDiContainer.Resolve<SerialProcessor>();
            var serverRpcHandler = new Interface.RpcHandler(rpcsProcessor, repository);
            playerRpcConnection.handlers.Add(serverRpcHandler);

            _model = model;
            _controller = controller;
        }
    }
}
