using Common.Protocols.Player.ClientInitializer;

namespace Player.ClientInitializer
{
    public class ClientInitializer
    {
        readonly Services.DI.IContainer _diContainer;
        readonly IClient.ISender _rpcSender;

        public ClientInitializer(Services.DI.IContainer diContainer, IClient.ISender rpcSender)
        {
            _diContainer = diContainer;
            _rpcSender = rpcSender;
        }

        public void SendInitialRpc()
        {
            var serverContext = new ServerContext
            {
                messanger = _diContainer
                   .Resolve<Messenger.PlayerComponent>()
                   .clientInitializer
                   .GetServerContext()
            };

            _rpcSender.Initialize(serverContext);
        }
    }
}
