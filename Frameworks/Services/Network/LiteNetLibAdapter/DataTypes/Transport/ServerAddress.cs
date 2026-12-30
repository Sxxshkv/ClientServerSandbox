namespace Services.Network.LiteNetLibAdapter
{
    public struct ServerAddress
    {
        public string ip;
        public ushort port;

        public override string ToString()
        {
            return $"{ip}:{port}";
        }
    }
}
