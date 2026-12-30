using PlayerProtocols.Player.Messenger;

namespace Player.Messenger.Interface
{
    public class ClientInitializer : IClientInitializer
    {
        public ServerContext GetServerContext()
        {
            return new ServerContext
            {
                initialMessages = new []
                {
                    "Welcome To The Server",
                    "You can send any messages for me, and i will return them back upside down"
                }
            };
        }
    }
}
