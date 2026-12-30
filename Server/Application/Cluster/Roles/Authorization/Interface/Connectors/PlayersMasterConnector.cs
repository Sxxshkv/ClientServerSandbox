using System;
using System.Collections;
using Cluster.Protocols.PlayersMaster.Authorization;
using Monitoring.Log;
using Network.Common;
using Network.Common.DataTypes;
using Services.Network.LiteNetLibAdapter;
using Services.Network;
using Services.Processes;
using Utilities.Operation.Extensions;

namespace Cluster.Roles.Authorization.Interface
{
    class PlayersMasterConnector
    {
        const string ConnectionTag = "Authorization to PlayersMaster connection";

        readonly Data.ConnectionsRepository _clusterConnectionsRepository;
        readonly INetwork _network;
        readonly ParallelProcessor _parallelProcessor;
        readonly IDefaultExceptionHandler _defaultExceptionHandler;
        readonly ILogger _logger;

        public PlayersMasterConnector(Services.DI.IContainer diContainer,
            Data.ConnectionsRepository clusterConnectionsRepository)
        {
            _parallelProcessor = diContainer.Resolve<ParallelProcessor>();
            _clusterConnectionsRepository = clusterConnectionsRepository;
            _network = diContainer.Resolve<INetwork>();
            _logger = diContainer.Resolve<ILogger>();
            _defaultExceptionHandler = diContainer.Resolve<IDefaultExceptionHandler>();
        }

        public void Connect(ServerAddress playersMasterServerAddress)
        {
            var connector = _network.CreateConnector<IConnection.IInitiator>(
                playersMasterServerAddress,
                Array.Empty<IRpcHandler>(),
                ConnectionTag
            );

            _parallelProcessor.StartProcess(() => ConnectProcess(connector), OnConnectFailed);
        }

        IEnumerator ConnectProcess(IConnection.IInitiator connector)
        {
            IConnectOperation operation = connector.Connect();
            IRpcConnection connection = operation.connection;

            _clusterConnectionsRepository.SetPlayersMasterConnection(connection);

            connection.stateMachine.onStateChanged.Subscribe(
                newState => OnConnectionStateChanged(connection, newState),
                _defaultExceptionHandler.OnException
            );

            connection.onUnhandledException.Subscribe(_defaultExceptionHandler.OnException);
            connection.onRpcException.Subscribe(_defaultExceptionHandler.OnException);

            yield return operation.WaitFinishedProcess();

            if (operation.isFailed)
            {
                OnConnectFailed(operation.exception);
            }
        }

        void OnConnectionStateChanged(IRpcConnection connection, RpcConnectionState newState)
        {
            if (newState == RpcConnectionState.Disconnected)
            {
                _logger.Log(Severity.Error, new LogData("Authorization role disconnected from PlayersMaster role"));
            }
        }

        void OnConnectFailed(Exception exception)
        {
            _logger.Log(Severity.Error, new LogData(exception));
        }
    }
}
