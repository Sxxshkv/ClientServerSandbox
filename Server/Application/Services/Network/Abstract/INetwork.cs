using System.Collections.Generic;
using Network.Common;
using Services.Network.LiteNetLibAdapter;

namespace Services.Network
{
    public interface INetwork
    {
        void AddConnectionHandler(IConnectionHandler handler);
        void AddRequestHandler(IRequestHandler handler);
        void RemoveConnectionHandler(IConnectionHandler handler);
        void RemoveRequestHandler(IRequestHandler handler);

        TConnectionInitiatorProtocol CreateConnector<TConnectionInitiatorProtocol>(ServerAddress serverAddress,
            IReadOnlyCollection<IRpcHandler> initialRpcHandlers, string exceptionsLogTag)
            where TConnectionInitiatorProtocol : IRpcConnectionInitiator;
    }
}
