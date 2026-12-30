namespace Services.Network.LiteNetLibAdapter
{
    public interface IConnector
    {
        IClient Connect(ServerAddress serverAddress, Settings settings);
    }
}
