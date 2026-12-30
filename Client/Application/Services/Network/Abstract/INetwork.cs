using System.Collections.Generic;
using Network.Common;
using Network.Common.Protocol.Request;
using Services.Network.LiteNetLibAdapter;

namespace Client.Services.Network
{
    public interface INetwork
    {
        TRequestCallerProtocol CreateRequester<TRequestCallerProtocol>(ServerAddress serverHost)
            where TRequestCallerProtocol : IRpcRequestCaller;

        TConnectionInitiatorProtocol CreateConnector<TConnectionInitiatorProtocol>(ServerAddress serverAddress,
            IReadOnlyCollection<IRpcHandler> initialRpcHandlers)
            where TConnectionInitiatorProtocol : IRpcConnectionInitiator;

        void Deinitialize();
    }
}
