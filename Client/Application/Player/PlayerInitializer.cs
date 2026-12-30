using Common.Protocols.Player.ClientInitializer;
using Network.Common;
using Services.DI;
using Services.Processes;

namespace Client.Player
{
    public class Initializer
    {
        readonly IRpcConnection _connection;
        readonly IContainer _diContainer;
        readonly SerialProcessor _serialProcessor;

        public Initializer(IRpcConnection connection, IContainer diContainer, SerialProcessor serialProcessor)
        {
            _connection = connection;
            _diContainer = diContainer;
            _serialProcessor = serialProcessor;
        }

        public IContainer Initialize(ServerContext serverContext)
        {
            var playerDiContainer = new Container(_diContainer);

            playerDiContainer.RegisterInstance(_connection);
            playerDiContainer.RegisterInstance(_serialProcessor);

            var messanger = new Messenger.PlayerComponent(playerDiContainer, serverContext.messanger);
            playerDiContainer.RegisterInstance(messanger);

            return playerDiContainer;
        }
    }
}
