namespace Services.Network.LiteNetLibAdapter
{
    public interface IListener
    {
        bool hasNewlyConnectedClients { get; }

        IClient PopClient();
    }
}
