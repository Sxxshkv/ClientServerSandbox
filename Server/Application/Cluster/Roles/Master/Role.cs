using Cluster.Roles.Master.Data;
using Monitoring.Log;
using Network.Common;
using Services.Network;
using Services.Processes;

namespace Cluster.Roles.Master
{
    public class Role : IRole
    {
        readonly IConnectionHandler[] _connectionHandlers;
        readonly INetwork _network;

        public Role(Services.DI.IContainer diContainer)
        {
            var registeredRolesRepository = new RegisteredRolesRepository();

            var logger = diContainer.Resolve<ILogger>();
            var parallelProcessor = diContainer.Resolve<ParallelProcessor>();

            var roleRegistrar = new Logic.RoleRegistrar(registeredRolesRepository, logger);

            var loadingStateObserver = new Logic.LoadingStateObserver(roleRegistrar, logger, parallelProcessor);

            var connectionHandlers = new IConnectionHandler[]
            {
                new RegisteredRoles.PlayersMaster.ConnectionHandler(diContainer, roleRegistrar, loadingStateObserver),
                new RegisteredRoles.Players.ConnectionHandler(diContainer, roleRegistrar, loadingStateObserver),
                new RegisteredRoles.Authorization.ConnectionHandler(diContainer, roleRegistrar, loadingStateObserver)
            };

            var network = diContainer.Resolve<INetwork>();

            foreach (IConnectionHandler connectionHandler in connectionHandlers)
            {
                network.AddConnectionHandler(connectionHandler);
            }

            _connectionHandlers = connectionHandlers;
            _network = network;

            loadingStateObserver.Load();
        }

        public void Deinitialize()
        {
            foreach (IConnectionHandler connectionHandler in _connectionHandlers)
            {
                _network.RemoveConnectionHandler(connectionHandler);
                connectionHandler.Deinitialize();
            }
        }
    }
}
