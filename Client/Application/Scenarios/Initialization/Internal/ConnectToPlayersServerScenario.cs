using System;
using System.Collections;
using Client.Servers.Players;
using Common.Protocols.Authorization;
using Monitoring.Log;
using Scenarios.Result;
using Services.DI;
using Utilities.Operation;
using Utilities.Operation.Extensions;

namespace Client.Scenarios.Initialization
{
    public class ConnectToPlayersServerScenario
    {
        public interface IResult { }

        public class SuccessResult : IResult
        {
            public IContainer playerDiContainer;
        }

        public class ErrorResult : IResult
        {
            public Exception exception;
        }

        readonly IContainer _diContainer;
        readonly Players _playersServer;
        readonly ILogger _logger;

        public ConnectToPlayersServerScenario(IContainer diContainer, Players playersServer)
        {
            _diContainer = diContainer;
            _playersServer = playersServer;
            _logger = diContainer.Resolve<ILogger>();
        }

        public IEnumerator Process(ScenarioResult<IResult> scenarioResult,
            PlayerServerClientInfo playerServerClientInfo)
        {
            _logger.Log(Severity.Info, new LogData("Connecting to players server..."));

            IOperation<IContainer> connectOperation = _playersServer.Connect(
                playerServerClientInfo.host,
                playerServerClientInfo.sessionToken
            );

            yield return connectOperation.WaitFinishedProcess();

            if (connectOperation.isFailed)
            {
                scenarioResult.SetResult(
                    new ErrorResult
                    {
                        exception = connectOperation.exception
                    }
                );

                yield break;
            }

            scenarioResult.SetResult(
                new SuccessResult
                {
                    playerDiContainer = connectOperation.result
                }
            );

            _logger.Log(Severity.Info, new LogData("Connected to players server!"));
        }
    }
}
