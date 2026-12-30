namespace Client.Services.LocalAccount.Interface
{
    class Model : IModel
    {
        public bool isRegistered => _repository.loginToken != null;
        public string loginToken => _repository.loginToken;
        public string publicPlayerId => _repository.publicPlayerId;

        readonly Data.Repository _repository;

        public Model(Data.Repository repository)
        {
            _repository = repository;
        }
    }
}
