using Client.Services.InputMessageContainer.Data;

namespace Client.Services.InputMessageContainer.Interface
{
    class Controller
        : IReader,
          IWriter
    {
        readonly Repository _repository;

        public Controller(Repository repository)
        {
            _repository = repository;
        }

        public void WriteMessage(string message)
        {
            _repository.PushMessage(message);
        }

        public string ReadMessage()
        {
            return _repository.PopMessage();
        }
    }
}
