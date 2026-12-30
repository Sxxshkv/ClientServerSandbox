using System;
using System.Collections.Generic;
using Cluster.Protocols.Master.PlayersMaster;
using Cluster.Roles.Master.DataTypes;
using Cluster.Roles.Master.Logic;
using Network.Common;
using Network.Common.DataTypes;
using Network.Server;
using Services.Processes;

namespace Cluster.Roles.Master.RegisteredRoles.PlayersMaster
{
    class ConnectionHandler
        : BaseConnectionHandler<IConnection, IConnection.DisconnectCodes>,
          IConnection.IAcceptor
    {
        readonly Services.DI.IContainer _diContainer;
        readonly IDictionary<string, RegisteredRole> _registeredRoles;
        readonly RoleRegistrar _roleRegistrar;
        readonly LoadingStateObserver _loadingStateObserver;
        readonly IDefaultExceptionHandler _defaultExceptionHandler;

        public ConnectionHandler(Services.DI.IContainer diContainer, RoleRegistrar roleRegistrar,
            LoadingStateObserver loadingStateObserver)
            : base(diContainer.Resolve<ParallelProcessor>(), diContainer.Resolve<Network.Common.IExceptionHandler>())
        {
            _diContainer = diContainer;
            _roleRegistrar = roleRegistrar;
            _loadingStateObserver = loadingStateObserver;
            _defaultExceptionHandler = diContainer.Resolve<IDefaultExceptionHandler>();

            _registeredRoles = new Dictionary<string, RegisteredRole>();
        }

        void IConnection.IAcceptor.Connect(IRpcConnection connection, Host incomingConnectionsHost)
        {
            if (_loadingStateObserver.IsStateReached(InitializationState.PlayersMasterStartAllowed))
            {
                throw new Exception("Attempt to connect second instance of PlayersMaster role");
            }

            var rpcSender = connection.GetSender<IClient.ISender>();

            var registeredRole = new RegisteredRole(
                _diContainer,
                _loadingStateObserver,
                rpcSender,
                incomingConnectionsHost
            );

            _registeredRoles.Add(connection.id, registeredRole);
            _roleRegistrar.RegisterRole(registeredRole);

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
            RegisteredRole registeredRole = _registeredRoles[connectionId];

            _roleRegistrar.UnregisterRole(registeredRole);
            _registeredRoles.Remove(connectionId);
        }
    }
}
