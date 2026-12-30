using Client.Services.InputMessageContainer.Data;

namespace Client.Services.InputMessageContainer.Interface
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
