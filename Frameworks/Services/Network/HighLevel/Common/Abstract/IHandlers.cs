namespace Network.Common
{
    public interface IHandlers
    {
        void Add(IRpcHandler rpcHandler, bool forbidden = false);
        void Remove(IRpcHandler rpcHandler);
        void Clear();
    }
}
