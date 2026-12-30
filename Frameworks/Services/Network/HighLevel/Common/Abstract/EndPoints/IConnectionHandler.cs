using System.Collections.Generic;
using Utilities.Operation;

namespace Network.Common
{
    public interface IConnectionHandler : IEndpoint
    {
        IOperation Connect(IRpcConnection connection, uint connectMethodHash, List<object> args);
        void Deinitialize();
    }
}
