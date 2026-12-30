using System;
using System.Collections;
using Client.Servers.Authorization;
using Common.Protocols.Authorization;
using Monitoring.Log;
using Network.Common;
using Network.Common.DataTypes;
using Scenarios.Result;
using Services.DI;
using Services.Network.LiteNetLibAdapter;
using Utilities.Extentions;
using Utilities.Operation;
using Utilities.Operation.Extensions;

namespace Client.Scenarios.Initialization
{
    public class AuthorizationScenario
    {
        public interface IResult { }

        public class ErrorResult : IResult
        {
            public Exception exception;
        }

        public class SuccessResult : IResult
        {
            public PlayerServerClientInfo playerServerClientInfo;
        }

        readonly IContainer _diContainer;
        readonly Authorization _authorizationServer;
        readonly ILogger _logger;

        public AuthorizationScenario(IContainer diContainer, Authorization authorizationServer)
        {
            _diContainer = diContainer;
            _authorizationServer = authorizationServer;
            _logger = diContainer.Resolve<ILogger>();
        }

        public IEnumerator Process(ScenarioResult<IResult> result)
        {
            _logger.Log(Severity.Info, new LogData($"Starting player registration..."));

            // TODO: handle registered user

            IOperation<PlayerServerClientInfo> registrationOperation = _authorizationServer.controller.Register();

            yield return registrationOperation.WaitFinishedProcess();

            if (registrationOperation.isFailed)
            {
                switch (registrationOperation.exception)
                {
                    case ServerUnreachableException:
                    case ClientIsOlderException:
                    case ClientIsNewerException:
                    case BaseProtocolException:
                        _logger.Log(Severity.Error, new LogData(registrationOperation.exception));
                        break;

                    default:
                        registrationOperation.exception.Rethrow();
                        yield break;
                }

                result.SetResult(
                    new ErrorResult
                    {
                        exception = registrationOperation.exception
                    }
                );

                yield break;
            }

            result.SetResult(
                new SuccessResult
                {
                    playerServerClientInfo = registrationOperation.result
                }
            );

            _logger.Log(Severity.Info, new LogData("Player registered!"));
            _logger.Log(Severity.Info, new LogData("Player logged in!"));
        }
    }
}
