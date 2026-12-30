using PlayerProtocols.Player.Messenger;

namespace Player.Messenger
{
    public interface IClientInitializer
    {
        ServerContext GetServerContext();
    }
}
