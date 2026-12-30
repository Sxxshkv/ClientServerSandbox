namespace Client.Services.LocalAccount.Logic
{
    class Logic
    {
        readonly Data.Repository _repository;

        public Logic(Data.Repository repository)
        {
            _repository = repository;
        }

        public void SetLoginToken(string loginToken)
        {
            _repository.SetLoginToken(loginToken);
        }
    }
}
