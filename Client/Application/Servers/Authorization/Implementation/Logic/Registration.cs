using System.Collections;
using Client.Services.HostResolver;
using Client.Services.Network;
using Common.Protocols.Authorization;
using Services.Network.LiteNetLibAdapter;
using Utilities.Extentions;
using Utilities.Operation;
using Utilities.Operation.Extensions;

namespace Client.Servers.Authorization.Logic
{
    class Registration
    {
        readonly INetwork _network;
        readonly HostResolver _hostResolver;
        readonly AccountCreationInfoFactory _accountCreationInfoFactory;
        readonly Services.LocalAccount.IController _localAccountController;

        public Registration(HostResolver hostResolver, INetwork network,
            AccountCreationInfoFactory accountCreationInfoFactory,
            Services.LocalAccount.IController localAccountController)
        {
            _hostResolver = hostResolver;
            _network = network;
            _accountCreationInfoFactory = accountCreationInfoFactory;
            _localAccountController = localAccountController;
        }

        public IEnumerator Process(Operation<PlayerServerClientInfo> operation)
        {
            yield return _hostResolver.operation.WaitFinishedProcess();

            if (_hostResolver.operation.isFailed)
            {
                _hostResolver.operation.exception.Rethrow();
                yield break;
            }

            ServerAddress serverAddress = _hostResolver.operation.result;

            IOperation<RegistrationInfo> provideAccountOperation = _network
               .CreateRequester<IRequest.ICaller>(serverAddress)
               .ProvideAccountAndLogin(_accountCreationInfoFactory.Generate());

            yield return provideAccountOperation.WaitFinishedProcess();

            if (provideAccountOperation.isFailed)
            {
                operation.SetException(provideAccountOperation.exception);

                yield break;
            }

            RegistrationInfo registrationInfo = provideAccountOperation.result;

            _localAccountController.SetLoginToken(registrationInfo.account.loginToken);

            operation.SetResult(registrationInfo.playerServerClientInfo);
        }
    }
}
