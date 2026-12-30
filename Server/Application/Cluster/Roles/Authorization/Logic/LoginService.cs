using System.Collections;
using Cluster.Protocols.PlayersMaster.Authorization;
using Cluster.Roles.Authorization.Data;
using Cluster.Roles.Authorization.DataTypes;
using Common.Protocols.Authorization;
using Utilities.Operation;
using Utilities.Operation.Extensions;

namespace Cluster.Roles.Authorization.Logic
{
    class LoginService
    {
        readonly AccountsRepository _accountsRepository;
        readonly ConnectionsRepository _clusterConnectionsRepository;

        public LoginService(AccountsRepository accountsRepository, ConnectionsRepository clusterConnectionsRepository)
        {
            _accountsRepository = accountsRepository;
            _clusterConnectionsRepository = clusterConnectionsRepository;
        }

        public IEnumerator LoginProcess(AsyncResult<PlayerServerClientInfo> rpcResult, string loginToken)
        {
            if (string.IsNullOrEmpty(loginToken))
            {
                throw new EmptyLoginTokenException();
            }

            if (!_accountsRepository.TryGet(loginToken, out AccountInfo accountInfo))
            {
                throw new LoginTokenNotFoundException();
            }

            IOperation<PlayerServerInfo> allocatePlayerOperation =
                _clusterConnectionsRepository.playersMasterSender.AllocatePlayer(accountInfo.playerId);

            yield return allocatePlayerOperation.WaitFinishedProcess();

            PlayerServerInfo playerServerInfo = allocatePlayerOperation.result;

            rpcResult.Set(
                new PlayerServerClientInfo
                {
                    host = playerServerInfo.host,
                    sessionToken = playerServerInfo.sessionToken
                }
            );
        }
    }
}
