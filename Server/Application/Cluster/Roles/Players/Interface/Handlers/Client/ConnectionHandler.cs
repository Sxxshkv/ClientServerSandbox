using Cluster.Roles.Players.Data;
using Common.Protocols.Connections.Players;
using Monitoring.Log;
using Network.Common;
using Network.Server;
using Player;
using Services.Processes;

namespace Cluster.Roles.Players.Interface.Client
{
    class ConnectionHandler
        : BaseConnectionHandler<IConnection, IConnection.DisconnectCodes>,
          IConnection.IAcceptor
    {
        readonly Logic.SubCluster.Players _subClusterPlayers;
        readonly ConnectionsRepository _connectionsRepository;
        readonly ILogger _logger;

        public ConnectionHandler(Services.DI.IContainer diContainer, Logic.SubCluster.Players subClusterPlayers,
            ConnectionsRepository connectionsRepository)
            : base(diContainer.Resolve<ParallelProcessor>(), diContainer.Resolve<Network.Common.IExceptionHandler>())
        {
            _subClusterPlayers = subClusterPlayers;
            _connectionsRepository = connectionsRepository;
            _logger = diContainer.Resolve<ILogger>();
        }

        void IConnection.IAcceptor.Connect(IRpcConnection connection, string sessionToken)
        {
            var initContext = new InitContext
            {
                connection = connection
            };

            StartPlayerInitialization(sessionToken, connection, initContext);
        }

        void StartPlayerInitialization(string sessionToken, IRpcConnection connection, InitContext initContext)
        {
            if (!_connectionsRepository.allowedClientsConnections)
            {
                throw new ClusterNotInitializedException();
            }

            var playerDefaultExceptionHandler = new Player.ExceptionHandler(_logger);

            initContext.defaultExceptionHandler = playerDefaultExceptionHandler;

            try
            {
                _subClusterPlayers.controller.CreateConsumer(sessionToken, initContext);

                var consumerWatcher = new ConsumerWatcher(
                    sessionToken,
                    _subClusterPlayers,
                    connection,
                    playerDefaultExceptionHandler
                );

                _subClusterPlayers.controller.StartConsumerInit(sessionToken, initContext);
            }
            catch (SubCluster.Worker.CandidateNotFoundException)
            {
                throw new SessionTokenNotFoundException();
            }
        }
    }
}
