using System;
using Cluster.Protocols.PlayersMaster.Authorization;
using Network.Common;
using Network.Common.DataTypes;
using Network.Server;
using Services.Processes;

namespace Cluster.Roles.PlayersMaster.Interface.Authorization
{
    class ConnectionHandler
        : BaseConnectionHandler<IConnection, IConnection.DisconnectCodes>,
          IConnection.IAcceptor
    {
        readonly ParallelProcessor _parallelProcessor;
        readonly Data.ConnectionsRepository _connectionsRepository;
        readonly Logic.PlayerAllocator _playerAllocator;
        readonly IDefaultExceptionHandler _defaultExceptionHandler;
        IRpcConnection _playerAuthorizationServerConnection;
        IRpcHandler _playerAuthorizationRpcHandler;

        public ConnectionHandler(Services.DI.IContainer diContainer, Data.ConnectionsRepository connectionsRepository,
            Logic.PlayerAllocator playerAllocator)
            : base(diContainer.Resolve<ParallelProcessor>(), diContainer.Resolve<Network.Common.IExceptionHandler>())
        {
            _connectionsRepository = connectionsRepository;
            _playerAllocator = playerAllocator;
            _parallelProcessor = diContainer.Resolve<ParallelProcessor>();
            _defaultExceptionHandler = diContainer.Resolve<IDefaultExceptionHandler>();
        }

        void IConnection.IAcceptor.Connect(IRpcConnection connection)
        {
            if (!_connectionsRepository.incomingConnectionsAllowed)
            {
                throw new Exception("PlayerMaster is not ready yet");
            }

            if (_playerAuthorizationServerConnection != null)
            {
                throw new Exception("Cannot handle more than one PlayerAuthorization server");
            }

            _playerAuthorizationServerConnection = connection;
            _playerAuthorizationRpcHandler = new RpcHandler(_parallelProcessor, _playerAllocator);
            _playerAuthorizationServerConnection.handlers.Add(_playerAuthorizationRpcHandler);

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
                RemoveConnection();

                if (connection.disconnectData is DisconnectWithException disconnectWithException)
                {
                    _defaultExceptionHandler.OnException(disconnectWithException.exception);
                }
            }
        }

        void RemoveConnection()
        {
            _playerAuthorizationServerConnection.handlers.Remove(_playerAuthorizationRpcHandler);
            _playerAuthorizationRpcHandler = null;
            _playerAuthorizationServerConnection = null;
        }
    }
}
