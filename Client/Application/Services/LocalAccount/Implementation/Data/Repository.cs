namespace Client.Services.LocalAccount.Data
{
    class Repository
    {
        public string publicPlayerId => _publicPlayerId;
        public string loginToken => _loginToken;

        string _publicPlayerId;
        string _loginToken;

        public Repository()
        {
            _publicPlayerId = Guid.Guid.Generate();
        }

        public void SetLoginToken(string newLoginToken)
        {
            _loginToken = newLoginToken;
        }
    }
}
