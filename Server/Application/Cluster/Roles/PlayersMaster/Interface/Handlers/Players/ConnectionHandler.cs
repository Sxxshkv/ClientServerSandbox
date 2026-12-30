using System;
using System.Collections.Generic;
using Cluster.Protocols.PlayersMaster.Players;
using Network.Common;
using Network.Common.DataTypes;
using Network.Server;
using Services.Processes;

namespace Cluster.Roles.PlayersMaster.Interface.Players
{
    class ConnectionHandler
        : BaseConnectionHandler<IConnection, IConnection.DisconnectCodes>,
          IConnection.IAcceptor
    {
        SubCluster.Master.IController _subClusterMasterController => _subClusterMaster.controller;

        readonly Services.DI.IContainer _diContainer;
        readonly Data.ConnectionsRepository _connectionsRepository;
        readonly SubCluster.Master.Master _subClusterMaster;
        readonly IDictionary<string, RpcHandler> _connectedPlayersServersByConnectionId;
        readonly IDictionary<string, string> _connectionIdWorkerIdMap;
        readonly IDefaultExceptionHandler _defaultExceptionHandler;

        public ConnectionHandler(Services.DI.IContainer diContainer, Data.ConnectionsRepository connectionsRepository,
            SubCluster.Master.Master subClusterMaster)
            : base(diContainer.Resolve<ParallelProcessor>(), diContainer.Resolve<Network.Common.IExceptionHandler>())
        {
            _diContainer = diContainer;
            _connectionsRepository = connectionsRepository;
            _subClusterMaster = subClusterMaster;
            _connectedPlayersServersByConnectionId = new Dictionary<string, RpcHandler>();
            _connectionIdWorkerIdMap = new Dictionary<string, string>();
            _defaultExceptionHandler = diContainer.Resolve<IDefaultExceptionHandler>();
        }

        void IConnection.IAcceptor.Connect(IRpcConnection connection, string workerId, Host incomingConnectionsHost,
            int cpuLoad)
        {
            if (!_connectionsRepository.incomingConnectionsAllowed)
            {
                throw new Exception("PlayerMaster is not ready yet");
            }

            _connectionIdWorkerIdMap[connection.id] = workerId;

            var rpcSender = connection.GetSender<IClient.ISender>();
            _subClusterMasterController.AddWorker(workerId, cpuLoad, rpcSender, incomingConnectionsHost);

            var rpcHandler = new RpcHandler(_diContainer, _subClusterMaster);

            _connectedPlayersServersByConnectionId.Add(connection.id, rpcHandler);
            connection.handlers.Add(rpcHandler);

            connection.stateMachine.onStateChanged.Subscribe(
                newState => OnConnectionStateChanged(connection, newState),
                _defaultExceptionHandler.OnException
            );

            connection.onUnhandledException.Subscribe(_defaultExceptionHandler.OnException);
            connection.onRpcException.Subscribe(_defaultExceptionHandler.OnException);
        }

        void OnConnectionStateChanged(IRpcConnection connection, RpcConnectionState newState)
        {
            if (newState == RpcConnectionState.Disconnected)
            {
                RemoveConnection(connection.id);

                if (connection.disconnectData is DisconnectWithException disconnectWithException)
                {
                    _defaultExceptionHandler.OnException(disconnectWithException.exception);
                }
            }
        }

        void RemoveConnection(string connectionId)
        {
            RpcHandler playersServer = _connectedPlayersServersByConnectionId[connectionId];

            playersServer.OnDisconnected();

            _connectedPlayersServersByConnectionId.Remove(connectionId);

            string workerId = _connectionIdWorkerIdMap[connectionId];
            _subClusterMasterController.RemoveWorker(workerId);
        }
    }
}
