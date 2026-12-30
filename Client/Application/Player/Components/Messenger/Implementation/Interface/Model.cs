using Client.Player.Messenger.Data;

namespace Client.Player.Messenger.Interface
{
    class Model : IModel
    {
        public bool hasMessage => _repository.hasMessage;

        readonly Repository _repository;

        public Model(Repository repository)
        {
            _repository = repository;
        }
    }
}
