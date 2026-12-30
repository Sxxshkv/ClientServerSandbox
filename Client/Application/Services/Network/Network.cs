using System;
using System.Buffers;
using System.Collections.Generic;
using Monitoring.Log;
using Services.Network.Client;
using Network.Common;
using Network.Common.Protocol.Request;
using Network.ExceptionLogger;
using Services.Network.LiteNetLibAdapter;
using Services.Network.LiteNetLibAdapter.Implementation;
using Services.Clock;
using Services.DI;
using Services.Processes;
using Services.Serializer.Binary;
using Services.Timer;
using NetworkSettingsAlias = Network.Common.DataTypes.Settings;
using NetworkTransportSettingsAlias = Services.Network.LiteNetLibAdapter.Settings;

namespace Client.Services.Network
{
    public class Component : INetwork
    {
        readonly ILogger _logger;
        readonly TimeSpan _connectingTimeout;
        readonly TimeSpan _requestTimeout;
        readonly IConnectorFactory _connectorFactory;
        readonly IRequesterFactory _requesterFactory;
        readonly Connector _connector;

        public Component(IContainer diContainer)
        {
            var logger = diContainer.Resolve<ILogger>();
            var parallelProcessor = diContainer.Resolve<ParallelProcessor>();
            var processDriver = diContainer.Resolve<IProcessorDriver>();
            var timer = diContainer.Resolve<ITimer>();
            var clock = diContainer.Resolve<IClock>();
            var bytesArrayPool = ArrayPool<byte>.Create();

            var networkSerializer = new Serializer(
                Utilities.Serialization.Config.NetworkSerializationForbiddenTypeNamePrefixes
            );

            networkSerializer.LoadTypeHashes();

            var networkSettings = new NetworkSettingsAlias
            {
                transportSettings = new NetworkTransportSettingsAlias
                {
                    disconnectTimeout = Config.network.disconnectTimeout
                },
                rpcResultTimeout = Config.network.rpcResultTimeout
            };

            var networkExceptionLogger = new NetworkLogger(logger);

            var connector = new Connector(
                clock,
                networkExceptionLogger,
                bytesArrayPool,
                Config.network.netVersion
            );

            var rpcSenderFactory = new RpcSenderFactory();

            var connectorFactory = new ConnectorFactory(
                parallelProcessor,
                processDriver,
                rpcSenderFactory,
                timer,
                connector,
                networkExceptionLogger,
                clock,
                networkSettings,
                networkSerializer
            );

            var requestFactory = new RequesterFactory(
                parallelProcessor,
                processDriver,
                timer,
                connector,
                networkSettings,
                clock,
                networkExceptionLogger,
                networkSerializer
            );

            _connectorFactory = connectorFactory;
            _requesterFactory = requestFactory;
            _connector = connector;
            _logger = logger;

            _connectingTimeout = Config.network.connectingTimeout;
            _requestTimeout = Config.network.requestTimeout;
        }

        public TRequestCallerProtocol CreateRequester<TRequestCallerProtocol>(ServerAddress serverHost)
            where TRequestCallerProtocol : IRpcRequestCaller
        {
            return _requesterFactory.GetRequester<TRequestCallerProtocol>(
                new RequestConfiguration
                {
                    serverAddress = serverHost,
                    connectTimeout = _connectingTimeout,
                    executeTimeout = _requestTimeout
                }
            );
        }

        public TConnectionInitiatorProtocol CreateConnector<TConnectionInitiatorProtocol>(ServerAddress serverAddress,
            IReadOnlyCollection<IRpcHandler> initialRpcHandlers)
            where TConnectionInitiatorProtocol : IRpcConnectionInitiator
        {
            return _connectorFactory.CreateConnector<TConnectionInitiatorProtocol>(
                new ConnectionConfiguration
                {
                    serverAddress = serverAddress,
                    timeout = _connectingTimeout,
                    initialRpcHandlers = initialRpcHandlers
                },
                OnException
            );
        }

        public void Deinitialize()
        {
            _connector.Deinitialize();
        }

        void OnException(Exception exception)
        {
            _logger.Log(Severity.Error, new LogData(exception).SetTags("Application"));
        }
    }
}
