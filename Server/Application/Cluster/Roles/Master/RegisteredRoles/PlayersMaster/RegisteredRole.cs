using System.Collections;
using Cluster.Protocols.Master.PlayersMaster;
using Cluster.Roles.Master.Data;
using Cluster.Roles.Master.DataTypes;
using Cluster.Roles.Master.Logic;
using Network.Common.DataTypes;
using Services.Processes;
using Utilities.Operation.Extensions;

namespace Cluster.Roles.Master.RegisteredRoles.PlayersMaster
{
    class RegisteredRole : IRegisteredRole
    {
        public Host incomingConnectionsHost => _incomingConnectionsHost;
        public bool isStarted => _isStarted;

        readonly LoadingStateObserver _loadingStateObserver;
        readonly IClient.ISender _rpcSender;
        readonly Host _incomingConnectionsHost;
        bool _isStarted;

        public RegisteredRole(Services.DI.IContainer diContainer, LoadingStateObserver loadingStateObserver,
            IClient.ISender rpcSender, Host incomingConnectionsHost)
        {
            _rpcSender = rpcSender;
            _incomingConnectionsHost = incomingConnectionsHost;
            _loadingStateObserver = loadingStateObserver;

            var parallelProcessor = diContainer.Resolve<ParallelProcessor>();

            parallelProcessor.StartProcess(WaitUntilStarted);
        }

        IEnumerator WaitUntilStarted()
        {
            while (!_loadingStateObserver.IsStateReached(InitializationState.PlayersMasterStartAllowed))
            {
                yield return null;
            }

            yield return _rpcSender
               .Start()
               .WaitFinishedProcess();

            _isStarted = true;
        }
    }
}
