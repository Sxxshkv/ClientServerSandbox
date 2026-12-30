using System;
using Common.Protocols.Exceptions;
using Network.Common;
using Network.Common.DataTypes;
using Player;
using SubCluster.Worker;

namespace Cluster.Roles.Players.Interface.Client
{
    class ConsumerWatcher
    {
        readonly string _sessionToken;
        readonly IRpcConnection _connection;
        readonly ExceptionHandler _exceptionHandler;
        readonly Logic.SubCluster.Players _subClusterPlayers;
        readonly Player.Player _consumer;

        public ConsumerWatcher(string sessionToken, Logic.SubCluster.Players subClusterPlayers,
            IRpcConnection connection, ExceptionHandler exceptionHandler)
        {
            _sessionToken = sessionToken;
            _subClusterPlayers = subClusterPlayers;
            _connection = connection;
            _exceptionHandler = exceptionHandler;
            _consumer = subClusterPlayers.model.consumers[sessionToken];

            _consumer.onStateChanged += OnConsumerStateChanged;

            connection.stateMachine.onStateChanged.Subscribe(OnConnectionStateChanged, exceptionHandler.OnException);
            connection.onRpcException.Subscribe(OnRpcException, exceptionHandler.OnException);
            connection.onUnhandledException.Subscribe(StartConsumerDeinit, exceptionHandler.OnException);

            exceptionHandler.onException += StartConsumerDeinit;
        }

        void OnConnectionStateChanged(RpcConnectionState newState)
        {
            if (newState == RpcConnectionState.Disconnected)
            {
                if (_connection.disconnectData is DisconnectWithException disconnectWithException)
                {
                    _exceptionHandler.OnException(disconnectWithException.exception);
                }
                else
                {
                    StartConsumerDeinit();
                }
            }
        }

        void OnConsumerStateChanged()
        {
            switch (_consumer.state)
            {
                case ConsumerState.Deiniting:

                    _consumer.onStateChanged -= OnConsumerStateChanged;
                    _connection.stateMachine.onStateChanged.Unsubscribe(OnConnectionStateChanged);
                    _connection.onRpcException.Unsubscribe(OnRpcException);
                    _connection.onUnhandledException.Unsubscribe(StartConsumerDeinit);
                    _exceptionHandler.onException -= StartConsumerDeinit;

                    _connection.Disconnect(_consumer.deinitContext?.code);
                    break;
            }
        }

        void StartConsumerDeinit(Exception exception = null)
        {
            switch (_consumer.state)
            {
                case ConsumerState.Initing:
                case ConsumerState.Inited:
                    _subClusterPlayers.controller.StartConsumerDeinit(_sessionToken, new DeinitContext(exception));
                    break;
            }
        }

        void OnRpcException(Exception exception)
        {
            if (exception is SoftProtocolException)
            {
                return;
            }

            _exceptionHandler.OnException(exception);
        }
    }
}
