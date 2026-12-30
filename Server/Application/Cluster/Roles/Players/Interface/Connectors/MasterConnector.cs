using System;
using System.Collections;
using System.Collections.Generic;
using Network.Common;
using Network.Common.DataTypes;
using Services.Network.LiteNetLibAdapter;
using Cluster.Protocols.Master.Players;
using Monitoring.Log;
using Services.Network;
using Services.Processes;
using Utilities.Operation;
using Utilities.Operation.Extensions;

namespace Cluster.Roles.Players.Interface
{
    class MasterConnector
    {
        const string ConnectionTag = "Players to Master connection";

        readonly Host _masterServerHost;
        readonly Data.ConnectionsRepository _connectionsRepository;
        readonly IReadOnlyCollection<IRpcHandler> _masterRpcHandlers;
        readonly ParallelProcessor _parallelProcessor;
        readonly INetwork _network;
        readonly IDefaultExceptionHandler _defaultExceptionHandler;
        readonly ILogger _logger;

        public MasterConnector(Services.DI.IContainer diContainer, Host masterServerHost,
            Data.ConnectionsRepository connectionsRepository, IReadOnlyCollection<IRpcHandler> masterRpcHandlers)
        {
            _masterServerHost = masterServerHost;
            _connectionsRepository = connectionsRepository;
            _masterRpcHandlers = masterRpcHandlers;
            _network = diContainer.Resolve<INetwork>();
            _parallelProcessor = diContainer.Resolve<ParallelProcessor>();
            _defaultExceptionHandler = diContainer.Resolve<IDefaultExceptionHandler>();
            _logger = diContainer.Resolve<ILogger>();
        }

        public void Connect()
        {
            _parallelProcessor.StartProcess(ConnectProcess, OnConnectFailed);
        }

        IEnumerator ConnectProcess()
        {
            var masterServerAddress = new AsyncResult<ServerAddress>();

            yield return _masterServerHost.ResolveHost(masterServerAddress);

            var masterConnector = _network.CreateConnector<IConnection.IInitiator>(
                masterServerAddress.Get(),
                _masterRpcHandlers,
                ConnectionTag
            );

            IConnectOperation operation = masterConnector.Connect();
            IRpcConnection connection = operation.connection;

            _connectionsRepository.SetMasterConnection(connection);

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
                _logger.Log(Severity.Error, new LogData("Players role disconnected from Master role"));
            }
        }

        void OnConnectFailed(Exception exception)
        {
            _logger.Log(Severity.Error, new LogData(exception));
        }
    }
}
