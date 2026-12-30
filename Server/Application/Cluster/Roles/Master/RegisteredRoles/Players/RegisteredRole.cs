using System.Collections;
using Cluster.Protocols.Master.Players;
using Cluster.Roles.Master.Data;
using Cluster.Roles.Master.DataTypes;
using Cluster.Roles.Master.Logic;
using Services.Processes;
using Utilities.Operation.Extensions;

namespace Cluster.Roles.Master.RegisteredRoles.Players
{
    class RegisteredRole : IRegisteredRole
    {
        public bool isStarted => _isStarted;

        readonly IClient.ISender _rpcSender;
        readonly LoadingStateObserver _loadingStateObserver;
        readonly RoleRegistrar _roleRegistrar;
        bool _isStarted;

        public RegisteredRole(Services.DI.IContainer diContainer, LoadingStateObserver loadingStateObserver,
            IClient.ISender rpcSender, RoleRegistrar roleRegistrar)
        {
            ParallelProcessor parallelProcessor = diContainer.Resolve<ParallelProcessor>();

            _rpcSender = rpcSender;
            _loadingStateObserver = loadingStateObserver;
            _roleRegistrar = roleRegistrar;

            parallelProcessor.StartProcess(WaitUntilStarted);
        }

        IEnumerator WaitUntilStarted()
        {
            while (!_loadingStateObserver.IsStateReached(InitializationState.PlayersMasterStarted))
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
