using System;
using System.Collections;
using Client.Servers.Authorization;
using Client.Servers.Players;
using Scenarios.Result;
using Services.DI;
using Utilities.Extentions;

namespace Client.Scenarios.Initialization
{
    public class InitializationScenario
    {
        public interface IResult { }

        public class NeedRestart : IResult { }

        public class SuccessResult : IResult
        {
            public IContainer playerDiContainer;
        }

        readonly IContainer _diContainer;
        readonly Authorization _authorizationServer;
        readonly Players _playersServer;

        public InitializationScenario(IContainer diContainer, Authorization authorizationServer, Players playersServer)
        {
            _diContainer = diContainer;
            _authorizationServer = authorizationServer;
            _playersServer = playersServer;
        }

        public IEnumerator Process(ScenarioResult<IResult> scenarioResult)
        {
            var authorizationScenarioResult = new ScenarioResult<AuthorizationScenario.IResult>();

            yield return new AuthorizationScenario(_diContainer, _authorizationServer).Process(
                authorizationScenarioResult
            );

            switch (authorizationScenarioResult.GetValue())
            {
                case AuthorizationScenario.SuccessResult successResult:
                    yield return HandleAuthorizationSuccess(scenarioResult, successResult);

                    break;

                case AuthorizationScenario.ErrorResult errorResult:
                    HandleAuthorizationError(scenarioResult, errorResult);

                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        IEnumerator HandleAuthorizationSuccess(ScenarioResult<IResult> scenarioResult,
            AuthorizationScenario.SuccessResult successResult)
        {
            var connectToPlayersServerScenarioResult = new ScenarioResult<ConnectToPlayersServerScenario.IResult>();

            yield return new ConnectToPlayersServerScenario(_diContainer, _playersServer).Process(
                connectToPlayersServerScenarioResult,
                successResult.playerServerClientInfo
            );

            ConnectToPlayersServerScenario.IResult connectResult = connectToPlayersServerScenarioResult.GetValue();

            IResult result;

            switch (connectResult)
            {
                case ConnectToPlayersServerScenario.ErrorResult errorResult:
                    errorResult.exception.Rethrow();
                    yield break;

                case ConnectToPlayersServerScenario.SuccessResult successConnectResult:
                    result = new SuccessResult
                    {
                        playerDiContainer = successConnectResult.playerDiContainer
                    };

                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(connectResult));
            }

            scenarioResult.SetResult(result);
        }

        void HandleAuthorizationError(ScenarioResult<IResult> scenarioResult,
            AuthorizationScenario.ErrorResult errorResult)
        {
            // TODO: Handle protocol exception types (errorResult)

            scenarioResult.SetResult(new NeedRestart());
        }
    }
}
