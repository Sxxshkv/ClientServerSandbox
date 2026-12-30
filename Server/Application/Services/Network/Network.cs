using System;
using System.Buffers;
using System.Collections.Generic;
using Monitoring.Log;
using Services.Network.Client;
using Network.Common;
using Network.ExceptionLogger;
using Services.Network.LiteNetLibAdapter;
using Network.Server;
using Server;
using Services.Clock;
using Services.Network.LiteNetLibAdapter.Implementation;
using Services.Processes;
using Services.Timer;
using CommonNetworkSettingsAlias = Network.Common.DataTypes.Settings;
using LiteNetLibAdapterSettingsAlias = Services.Network.LiteNetLibAdapter.Settings;

namespace Services.Network
{
    public class Network : INetwork
    {
        readonly ILogger _logger;
        readonly IClock _clock;
        readonly TimeSpan _connectingTimeout;
        readonly ConnectionsListener _connectionsListener;
        readonly List<IConnectionHandler> _connectionHandlers;
        readonly List<IRequestHandler> _requestHandlers;
        readonly IConnectorFactory _connectorFactory;
        readonly Listener _listener;
        readonly Connector _connector;

        public Network(DI.IContainer diContainer)
        {
            var logger = diContainer.Resolve<ILogger>();
            var clock = diContainer.Resolve<IClock>();
            var parallelProcessor = diContainer.Resolve<ParallelProcessor>();
            var processorDriver = diContainer.Resolve<IProcessorDriver>();
            var timer = diContainer.Resolve<ITimer>();
            var networkExceptionLogger = new NetworkLogger(logger);
            var bytesArrayPool = ArrayPool<byte>.Create();

            var networkSettings = new CommonNetworkSettingsAlias
            {
                transportSettings = new LiteNetLibAdapterSettingsAlias
                {
                    disconnectTimeout = Config.network.disconnectTimeout
                },
                rpcResultTimeout = Config.network.rpcResultTimeout
            };

            var listener = new Listener(
                clock,
                networkSettings.transportSettings,
                networkExceptionLogger,
                networkExceptionLogger,
                bytesArrayPool,
                Config.network.maxConcurrentConnections,
                Config.network.port,
                Config.network.netVersion
            );

            var connector = new Connector(clock, networkExceptionLogger, bytesArrayPool, Config.network.netVersion);

            var networkSerializer = new Serializer.Binary.Serializer(
                Utilities.Serialization.Config.NetworkSerializationForbiddenTypeNamePrefixes
            );

            networkSerializer.LoadTypeHashes();

            IRpcSenderFactory rpcSenderFactory = new RpcSenderFactory();

            IConnectorFactory connectorFactory = new ConnectorFactory(
                parallelProcessor,
                processorDriver,
                rpcSenderFactory,
                timer,
                connector,
                networkExceptionLogger,
                clock,
                networkSettings,
                networkSerializer
            );

            var connectionsListener = new ConnectionsListener(
                parallelProcessor,
                processorDriver,
                rpcSenderFactory,
                timer,
                listener,
                networkSettings,
                networkSerializer,
                networkExceptionLogger
            );

            _listener = listener;
            _connector = connector;
            _connectionsListener = connectionsListener;
            _logger = logger;
            _clock = clock;
            _connectingTimeout = Config.network.connectingTimeout;
            _connectorFactory = connectorFactory;

            _connectionHandlers = new List<IConnectionHandler>();
            _requestHandlers = new List<IRequestHandler>();
        }

        public void AddConnectionHandler(IConnectionHandler handler)
        {
            _connectionHandlers.Add(handler);
        }

        public void AddRequestHandler(IRequestHandler handler)
        {
            _requestHandlers.Add(handler);
        }

        public void RemoveConnectionHandler(IConnectionHandler handler)
        {
            _connectionHandlers.Remove(handler);
        }

        public void RemoveRequestHandler(IRequestHandler handler)
        {
            _requestHandlers.Remove(handler);
        }

        public TConnectionInitiatorProtocol CreateConnector<TConnectionInitiatorProtocol>(ServerAddress serverAddress,
            IReadOnlyCollection<IRpcHandler> initialRpcHandlers, string exceptionsLogTag)
            where TConnectionInitiatorProtocol : IRpcConnectionInitiator
        {
            return _connectorFactory.CreateConnector<TConnectionInitiatorProtocol>(
                new ConnectionConfiguration
                {
                    serverAddress = serverAddress,
                    timeout = _connectingTimeout,
                    initialRpcHandlers = initialRpcHandlers
                },
                exception => OnException(exception, exceptionsLogTag)
            );
        }

        public void Start()
        {
            _connectionsListener.StartAcceptingConnectionsProcess(
                _logger,
                _clock,
                _connectionHandlers,
                _requestHandlers
            );
        }

        public void Deinitialize()
        {
            _connectionsListener.StopAcceptingConnectionsProcess();
            _listener.Deinitialize();
            _connector.Deinitialize();
        }

        void OnException(Exception exception, string source)
        {
            _logger.Log(Severity.Error, new LogData(exception).SetTags(source));
        }
    }
}
