using System;
using System.Collections;
using System.Collections.Generic;
using Cluster.Protocols.PlayersMaster.Players;
using Monitoring.Log;
using Network.Common;
using Network.Common.DataTypes;
using Services.Network.LiteNetLibAdapter;
using Services.Network;
using Services.Processes;
using Utilities.Operation.Extensions;

namespace Cluster.Roles.Players.Interface
{
    class PlayersMasterConnector
    {
        const string ConnectionTag = "Players to PlayersMaster connection";

        readonly Data.ConnectionsRepository _connectionsRepository;
        readonly string _workerId;
        readonly Host _publicSelfHost;
        readonly IReadOnlyCollection<IRpcHandler> _playersMasterRpcHandlers;
        readonly INetwork _network;
        readonly ParallelProcessor _parallelProcessor;
        readonly IDefaultExceptionHandler _defaultExceptionHandler;
        readonly ILogger _logger;

        public PlayersMasterConnector(Services.DI.IContainer diContainer,
            Data.ConnectionsRepository connectionsRepository, string workerId, Host publicSelfHost,
            IReadOnlyCollection<IRpcHandler> playersMasterRpcHandlers)
        {
            _connectionsRepository = connectionsRepository;
            _workerId = workerId;
            _publicSelfHost = publicSelfHost;
            _playersMasterRpcHandlers = playersMasterRpcHandlers;
            _network = diContainer.Resolve<INetwork>();
            _parallelProcessor = diContainer.Resolve<ParallelProcessor>();
            _defaultExceptionHandler = diContainer.Resolve<IDefaultExceptionHandler>();
            _logger = diContainer.Resolve<ILogger>();
        }

        public void Connect(ServerAddress playersMasterServerAddress)
        {
            var connector = _network.CreateConnector<IConnection.IInitiator>(
                playersMasterServerAddress,
                _playersMasterRpcHandlers,
                ConnectionTag
            );

            _parallelProcessor.StartProcess(() => ConnectProcess(connector), OnConnectFailed);
        }

        IEnumerator ConnectProcess(IConnection.IInitiator connector)
        {
            // TODO: Get CPU load
            IConnectOperation operation = connector.Connect(_workerId, _publicSelfHost, 0);
            IRpcConnection connection = operation.connection;

            _connectionsRepository.SetPlayersMasterConnection(connection);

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
                _logger.Log(Severity.Error, new LogData("Players role disconnected from PlayersMaster role"));
            }
        }

        void OnConnectFailed(Exception exception)
        {
            _logger.Log(Severity.Error, new LogData(exception));
        }
    }
}
