using System;
using Network.Common;

namespace Services.Network.Client
{
    public interface IConnectorFactory
    {
        TConnectionInitiatorProtocol CreateConnector<TConnectionInitiatorProtocol>(
            ConnectionConfiguration connectionConfiguration, Action<Exception> onException)
            where TConnectionInitiatorProtocol : IRpcConnectionInitiator;
    }
}
