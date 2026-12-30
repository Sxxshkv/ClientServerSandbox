using Common.Protocols.Authorization;
using Utilities.Operation;

namespace Client.Servers.Authorization
{
    public interface IController
    {
        IOperation<PlayerServerClientInfo> Register();
        IOperation<PlayerServerClientInfo> Login();
    }
}
