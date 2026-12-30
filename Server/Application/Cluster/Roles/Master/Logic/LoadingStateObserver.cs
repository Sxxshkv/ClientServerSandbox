using System;
using System.Collections;
using Cluster.Roles.Master.DataTypes;
using Monitoring.Log;
using Services.Processes;

namespace Cluster.Roles.Master.Logic
{
    class LoadingStateObserver
    {
        readonly RoleRegistrar _roleRegistrar;
        readonly ILogger _logger;
        readonly ParallelProcessor _parallelProcessor;
        InitializationState _initializationState;

        public LoadingStateObserver(RoleRegistrar roleRegistrar, ILogger logger, ParallelProcessor parallelProcessor)
        {
            _roleRegistrar = roleRegistrar;
            _logger = logger;
            _parallelProcessor = parallelProcessor;
        }

        public bool IsStateReached(InitializationState state)
        {
            return _initializationState >= state;
        }

        public void Load()
        {
            _parallelProcessor.StartProcess(
                LoadProcess,
                exception => throw new Exception($"Master load failed: {exception.Message}", exception)
            );
        }

        IEnumerator LoadProcess()
        {
            _logger.Log(Severity.Info, new LogData("Master loading cluster started..."));

            //TODO: Wait other roles
            yield return WaitPlayersMaster();
            yield return WaitAuthorization();

            _logger.Log(Severity.Info, new LogData("Master server: cluster loading finished!"));
        }

        IEnumerator WaitPlayersMaster()
        {
            RegisteredRoles.PlayersMaster.RegisteredRole playersMasterRole;

            while ((playersMasterRole = _roleRegistrar.FindRole<RegisteredRoles.PlayersMaster.RegisteredRole>())
             == null)
            {
                yield return null;
            }

            SetState(InitializationState.PlayersMasterStartAllowed);

            while (!playersMasterRole.isStarted)
            {
                yield return null;
            }

            SetState(InitializationState.PlayersMasterStarted);
        }

        IEnumerator WaitAuthorization()
        {
            RegisteredRoles.Authorization.RegisteredRole authorizationRole;

            while ((authorizationRole = _roleRegistrar.FindRole<RegisteredRoles.Authorization.RegisteredRole>())
             == null)
            {
                yield return null;
            }

            SetState(InitializationState.PlayerAuthorizationStartAllowed);

            while (!authorizationRole.isStarted)
            {
                yield return null;
            }

            SetState(InitializationState.PlayerAuthorizationStarted);
        }

        void SetState(InitializationState nextState)
        {
            if (IsStateReached(nextState))
            {
                throw new InvalidInitializationStateOrder(nextState, _initializationState);
            }

            _initializationState = nextState;
        }
    }
}
