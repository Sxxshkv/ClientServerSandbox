namespace Services.Network.LiteNetLibAdapter
{
    class Version : IVersion
    {
        public int localVersion { get; set; }
        public int? remoteVersion { get; set; }
    }
}
