using Client.Player.Messenger.Data;
using PlayerProtocols.Player.Messenger;
using Utilities.Operation;

namespace Client.Player.Messenger.Interface
{
    class Controller : IController
    {
        readonly Repository _repository;
        readonly IServer.ISender _rpcSender;

        public Controller(Repository repository, IServer.ISender rpcSender)
        {
            _repository = repository;
            _rpcSender = rpcSender;
        }

        public string PopMessage()
        {
            return _repository.PopMessage();
        }

        public IOperation SendMessage(string message)
        {
            return _rpcSender.ProcessMessage(message);
        }
    }
}
