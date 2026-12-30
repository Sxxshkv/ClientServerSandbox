using Client.Services.HostResolver;
using Client.Services.Network;
using Network.Common.DataTypes;
using Services.DI;
using Services.Processes;

namespace Client.Servers.Authorization
{
    public class Authorization
    {
        public IController controller => _controller;

        readonly IController _controller;

        public Authorization(IContainer diContainer, Host authorizationHost,
            Services.LocalAccount.IModel localAccountModel, Services.LocalAccount.IController localAccountController)
        {
            ParallelProcessor parallelProcessor = diContainer.Resolve<ParallelProcessor>();
            INetwork network = diContainer.Resolve<INetwork>();

            var hostResolver = new HostResolver(parallelProcessor, authorizationHost);

            var accountCreationInfoFactory = new Logic.AccountCreationInfoFactory(localAccountModel);
            var login = new Logic.Login(hostResolver, network, localAccountModel);

            var registration = new Logic.Registration(
                hostResolver,
                network,
                accountCreationInfoFactory,
                localAccountController
            );

            var controller = new Interface.Controller(diContainer, login, registration);

            _controller = controller;
        }
    }
}
