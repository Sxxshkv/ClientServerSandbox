using Network.Common;
using Network.Common.DataTypes;
using Services.Network;

namespace Cluster.Roles.Authorization
{
    public class Role : IRole
    {
        readonly Data.ConnectionsRepository _clusterConnectionsRepository;
        readonly INetwork _network;
        readonly IRequestHandler _requestHandler;

        public Role(Services.DI.IContainer diContainer, Host masterServerHost)
        {
            INetwork network = diContainer.Resolve<INetwork>();

            var connectionsRepository = new Data.ConnectionsRepository();
            var accountsRepository = new Data.AccountsRepository();

            var playersMasterConnector = new Interface.PlayersMasterConnector(diContainer, connectionsRepository);
            var masterRpcHandler = new Interface.Master.RpcHandler(diContainer, playersMasterConnector);

            var masterConnector = new Interface.MasterConnector(
                diContainer,
                masterServerHost,
                connectionsRepository,
                masterRpcHandler
            );

            var loginService = new Logic.LoginService(accountsRepository, connectionsRepository);
            var registrationService = new Logic.RegistrationService(accountsRepository);

            var requestHandler = new Interface.Client.RequestHandler(
                diContainer,
                connectionsRepository,
                loginService,
                registrationService
            );

            network.AddRequestHandler(requestHandler);

            _clusterConnectionsRepository = connectionsRepository;
            _network = network;
            _requestHandler = requestHandler;

            masterConnector.Connect();
        }

        public void Deinitialize()
        {
            _network.RemoveRequestHandler(_requestHandler);

            _clusterConnectionsRepository.playersMasterConnection?.Disconnect(
                Protocols.PlayersMaster.Authorization.IConnection.DisconnectCodes.RoleStopped
            );

            _clusterConnectionsRepository.masterConnection?.Disconnect(
                Protocols.Master.Authorization.IConnection.DisconnectCodes.RoleStopped
            );
        }
    }
}
