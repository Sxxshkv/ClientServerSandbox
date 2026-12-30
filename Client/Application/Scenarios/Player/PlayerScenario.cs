using System.Collections;
using Monitoring.Log;
using Services.DI;
using Utilities.Operation.Extensions;

namespace Client.Scenarios.Player
{
    public class PlayerScenario
    {
        Client.Player.Messenger.IModel _messengerModel => _messenger.model;
        Client.Player.Messenger.IController _messengerController => _messenger.controller;
        Services.InputMessageContainer.IModel _inputMessagesModel => _inputMessageContainer.model;
        Services.InputMessageContainer.IReader _inputMessagesReader => _inputMessageContainer.reader;

        readonly Client.Player.Messenger.PlayerComponent _messenger;
        readonly Services.InputMessageContainer.Component _inputMessageContainer;
        readonly ILogger _logger;

        public PlayerScenario(IContainer playerDiContainer)
        {
            _messenger = playerDiContainer.Resolve<Client.Player.Messenger.PlayerComponent>();
            _inputMessageContainer = playerDiContainer.Resolve<Services.InputMessageContainer.Component>();
            _logger = playerDiContainer.Resolve<ILogger>();
        }

        public IEnumerator Process()
        {
            while (true)
            {
                while (_messengerModel.hasMessage)
                {
                    string message = _messengerController.PopMessage();

                    _logger.Log(Severity.Info, new LogData($"Server message: {message}"));
                }

                while (_inputMessagesModel.hasMessage)
                {
                    string inputMessage = _inputMessagesReader.ReadMessage();

                    yield return _messengerController
                       .SendMessage(inputMessage)
                       .WaitFinishedProcess();
                }

                yield return null;
            }
        }
    }
}
