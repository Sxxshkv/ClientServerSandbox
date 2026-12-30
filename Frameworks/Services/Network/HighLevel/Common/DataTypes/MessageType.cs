namespace Network.Common.DataTypes
{
    public enum MessageType : byte
    {
        Rpc = 1,
        Result = 2,
        BeginBatch = 3,
        EndBatch = 4,
        UnreliableRpc = 5,
        ResultAck = 6
    }
}
