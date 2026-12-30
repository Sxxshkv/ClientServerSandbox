using Utilities.Operation;

namespace Network.Common
{
    public interface IConnectOperation : IOperation
    {
        IRpcConnection connection { get; }
    }
}
