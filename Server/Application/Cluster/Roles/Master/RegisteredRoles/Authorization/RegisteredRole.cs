using System.Collections;
using Cluster.Protocols.Master.Authorization;
using Cluster.Roles.Master.Data;
using Cluster.Roles.Master.DataTypes;
using Cluster.Roles.Master.Logic;
using Services.Processes;
using Utilities.Operation.Extensions;

namespace Cluster.Roles.Master.RegisteredRoles.Authorization
{
    class RegisteredRole : IRegisteredRole
    {
        public bool isStarted => _isStarted;

        readonly IClient.ISender _rpcSender;
        readonly RoleRegistrar _roleRegistrar;
        readonly LoadingStateObserver _loadingStateObserver;
        bool _isStarted;

        public RegisteredRole(Services.DI.IContainer diContainer, LoadingStateObserver loadingStateObserver,
            IClient.ISender rpcSender, RoleRegistrar roleRegistrar)
        {
            ParallelProcessor parallelProcessor = diContainer.Resolve<ParallelProcessor>();

            _loadingStateObserver = loadingStateObserver;
            _rpcSender = rpcSender;
            _roleRegistrar = roleRegistrar;

            parallelProcessor.StartProcess(WaitUntilStarted);
        }

        IEnumerator WaitUntilStarted()
        {
            while (!_loadingStateObserver.IsStateReached(InitializationState.PlayerAuthorizationStartAllowed))
            {
                yield return null;
            }

            var playersMaster = _roleRegistrar.FindRole<PlayersMaster.RegisteredRole>();

            yield return _rpcSender
               .Start(playersMaster.incomingConnectionsHost)
               .WaitFinishedProcess();

            _isStarted = true;
        }
    }
}
