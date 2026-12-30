using Network.Common.DataTypes;
using Server;
using Utilities.Network;

namespace Cluster.Roles
{
    class RolesFactory
    {
        readonly Services.DI.IContainer _diContainer;
        readonly Host _masterServerHost;
        readonly Host _selfHost;
        readonly Host _publicSelfHost;

        public RolesFactory(Services.DI.IContainer diContainer)
        {
            string selfIpAddress = SelfIpProvider.GetSelfIpAddress();

            _masterServerHost = Config.network.masterServerHost;

            _selfHost = new Host
            {
                name = selfIpAddress,
                port = Config.network.port
            };

            _publicSelfHost = new Host
            {
                name = Config.network.publicSelfHostName,
                port = Config.network.port
            };

            _diContainer = diContainer;
        }

        public IRole[] CreateRoles()
        {
            return new IRole[]
            {
                new Master.Role(_diContainer),
                new PlayersMaster.Role(_diContainer, _masterServerHost, _selfHost),
                new Players.Role(_diContainer, _masterServerHost, _publicSelfHost),
                new Authorization.Role(_diContainer, _masterServerHost)
            };
        }
    }
}
