using System.Collections;
using Common.Protocols.Authorization;
using Network.Common;
using Network.Common.DataTypes;
using Network.Server;
using Services.Processes;
using Utilities.Operation;

namespace Cluster.Roles.Authorization.Interface.Client
{
    class RequestHandler
        : BaseRequestHandler<IRequest>,
          IRequest.IExecutor
    {
        readonly Data.ConnectionsRepository _connectionsRepository;
        readonly Logic.LoginService _loginService;
        readonly Logic.RegistrationService _registrationService;

        public RequestHandler(Services.DI.IContainer diContainer, Data.ConnectionsRepository connectionsRepository,
            Logic.LoginService loginService, Logic.RegistrationService registrationService)
            : base(diContainer.Resolve<ParallelProcessor>(), diContainer.Resolve<IExceptionHandler>())
        {
            _connectionsRepository = connectionsRepository;
            _loginService = loginService;
            _registrationService = registrationService;
        }

        IEnumerator IRequest.IExecutor.Login(RpcResult<PlayerServerClientInfo> rpcResult, string loginToken)
        {
            ValidateClusterInitialized();

            var asyncResult = new AsyncResult<PlayerServerClientInfo>();
            yield return _loginService.LoginProcess(asyncResult, loginToken);

            rpcResult.Set(asyncResult.Get());
        }

        IEnumerator IRequest.IExecutor.ProvideAccountAndLogin(RpcResult<RegistrationInfo> rpcResult,
            AccountCreationInfo accountCreationInfo)
        {
            ValidateClusterInitialized();

            string loginToken = _registrationService.RegistrationProcess(accountCreationInfo.publicPlayerId);

            var loginAsyncResult = new AsyncResult<PlayerServerClientInfo>();
            yield return _loginService.LoginProcess(loginAsyncResult, loginToken);

            PlayerServerClientInfo playerServerClientInfo = loginAsyncResult.Get();

            rpcResult.Set(
                new RegistrationInfo
                {
                    account = new Account
                    {
                        loginToken = loginToken,
                    },
                    playerServerClientInfo = playerServerClientInfo
                }
            );
        }

        void ValidateClusterInitialized()
        {
            if (!_connectionsRepository.allowedClientsConnections)
            {
                throw new ClusterNotInitializedException();
            }
        }
    }
}
