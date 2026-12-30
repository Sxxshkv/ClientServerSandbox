using System;
using System.Collections;
using Client.Servers.Authorization;
using Client.Servers.Players;
using Monitoring.Log;
using Scenarios.Result;
using Services.DI;
using Services.Processes;
using Client.Scenarios.Player;

namespace Client.Scenarios
{
    public class RootScenarioRunner
    {
        readonly IContainer _diContainer;
        readonly ParallelProcessor _parallelProcessor;
        readonly Authorization _authorizationServer;
        readonly Players _playersServer;
        readonly ILogger _logger;

        public RootScenarioRunner(IContainer diContainer, Authorization authorizationServer, Players playersServer)
        {
            _diContainer = diContainer;
            _authorizationServer = authorizationServer;
            _playersServer = playersServer;
            _parallelProcessor = diContainer.Resolve<ParallelProcessor>();
            _logger = diContainer.Resolve<ILogger>();
        }

        public void Run()
        {
            _parallelProcessor.StartProcess(MainFlow);
        }

        IEnumerator MainFlow()
        {
            var initializationScenarioResult = new ScenarioResult<Initialization.InitializationScenario.IResult>();

            yield return new Initialization.InitializationScenario(_diContainer, _authorizationServer, _playersServer)
               .Process(initializationScenarioResult);

            var initializationScenarioResultValue = initializationScenarioResult.GetValue();

            switch (initializationScenarioResultValue)
            {
                case Initialization.InitializationScenario.NeedRestart:
                    _logger.Log(Severity.Error, new LogData("Some problems with initialization. Need rerun"));
                    break;

                case Initialization.InitializationScenario.SuccessResult successResult:
                    IContainer playerDiContainer = successResult.playerDiContainer;

                    yield return new PlayerScenario(playerDiContainer).Process();

                    break;

                default:
                    throw new Exception("Unexpected player initialization scenario result type")
                    {
                        Data =
                        {
                            {
                                "Type", initializationScenarioResultValue.GetType()
                                   .Name
                            }
                        }
                    };
            }
        }
    }
}
