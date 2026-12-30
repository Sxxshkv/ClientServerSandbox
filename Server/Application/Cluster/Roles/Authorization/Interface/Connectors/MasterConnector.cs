using System;
using System.Collections;
using Cluster.Protocols.Master.Authorization;
using Monitoring.Log;
using Network.Common;
using Network.Common.DataTypes;
using Services.Network.LiteNetLibAdapter;
using Services.Network;
using Services.Processes;
using Utilities.Operation;
using Utilities.Operation.Extensions;

namespace Cluster.Roles.Authorization.Interface
{
    class MasterConnector
    {
        const string ConnectionTag = "Authorization to Master connection";

        readonly IDefaultExceptionHandler _defaultExceptionHandler;
        readonly Host _masterServerHost;
        readonly Data.ConnectionsRepository _clusterConnectionsRepository;
        readonly Master.RpcHandler _masterRpcHandler;
        readonly ParallelProcessor _parallelProcessor;
        readonly INetwork _network;
        readonly ILogger _logger;

        public MasterConnector(Services.DI.IContainer diContainer, Host masterServerHost,
            Data.ConnectionsRepository clusterConnectionsRepository, Master.RpcHandler masterRpcHandler)
        {
            _parallelProcessor = diContainer.Resolve<ParallelProcessor>();
            _masterServerHost = masterServerHost;
            _clusterConnectionsRepository = clusterConnectionsRepository;
            _masterRpcHandler = masterRpcHandler;
            _network = diContainer.Resolve<INetwork>();
            _logger = diContainer.Resolve<ILogger>();
            _defaultExceptionHandler = diContainer.Resolve<IDefaultExceptionHandler>();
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
                new[]
                {
                    _masterRpcHandler
                },
                ConnectionTag
            );

            IConnectOperation operation = masterConnector.Connect();
            IRpcConnection connection = operation.connection;

            _clusterConnectionsRepository.SetMasterConnection(connection);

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
                _logger.Log(Severity.Error, new LogData("Authorization role disconnected from Master role"));
            }
        }

        void OnConnectFailed(Exception exception)
        {
            _logger.Log(Severity.Error, new LogData(exception));
        }
    }
}
