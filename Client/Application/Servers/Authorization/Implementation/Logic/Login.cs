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
    class Login
    {
        readonly HostResolver _hostResolver;
        readonly INetwork _network;
        readonly Services.LocalAccount.IModel _localAccountModel;

        public Login(HostResolver hostResolver, INetwork network, Services.LocalAccount.IModel localAccountModel)
        {
            _hostResolver = hostResolver;
            _network = network;
            _localAccountModel = localAccountModel;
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

            IOperation<PlayerServerClientInfo> loginOperation = _network
               .CreateRequester<IRequest.ICaller>(serverAddress)
               .Login(_localAccountModel.loginToken);

            yield return loginOperation.WaitFinishedProcess();

            if (loginOperation.isFailed)
            {
                operation.SetException(loginOperation.exception);
                yield break;
            }

            operation.SetResult(loginOperation.result);
        }
    }
}
