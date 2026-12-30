namespace Services.Network.LiteNetLibAdapter
{
    public interface IVersion
    {
        int localVersion { get; }
        int? remoteVersion { get; }
    }
}
