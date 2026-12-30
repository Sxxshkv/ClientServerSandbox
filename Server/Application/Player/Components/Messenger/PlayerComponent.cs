using Network.Common;
using PlayerProtocols.Player.Messenger;
using Services.DI;

namespace Player.Messenger
{
    public class PlayerComponent
    {
        public IClientInitializer clientInitializer => _clientInitializer;

        readonly Interface.ClientInitializer _clientInitializer;

        public PlayerComponent(IContainer playerDiContainer)
        {
            var clientInitializer = new Interface.ClientInitializer();

            var logic = new Logic.Logic();

            var clientRpcHandler = new Interface.ClientRpcHandler(playerDiContainer, logic);

            var playerRpcConnection = playerDiContainer.Resolve<IRpcConnection>();
            playerRpcConnection.handlers.Add(clientRpcHandler);

            var rpcSender = playerRpcConnection.GetSender<IClient.ISender>();
            var triggers = new Interface.Triggers(logic, rpcSender);

            _clientInitializer = clientInitializer;
        }
    }
}
