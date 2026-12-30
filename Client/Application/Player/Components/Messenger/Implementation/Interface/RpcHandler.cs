using Client.Player.Messenger.Data;
using Network.Common;
using PlayerProtocols.Player.Messenger;
using Services.Processes;

namespace Client.Player.Messenger.Interface
{
    class RpcHandler
        : BaseRpcHandler<IClient>,
          IClient.IReceiver
    {
        readonly Repository _repository;

        public RpcHandler(SerialProcessor rpcsProcessor, Repository repository)
            : base(rpcsProcessor)
        {
            _repository = repository;
        }

        void IClient.IReceiver.AddMessage(string message)
        {
            _repository.PushMessage(message);
        }
    }
}
