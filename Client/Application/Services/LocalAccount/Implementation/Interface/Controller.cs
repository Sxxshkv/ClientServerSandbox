namespace Client.Services.LocalAccount.Interface
{
    class Controller : IController
    {
        readonly Logic.Logic _logic;

        public Controller(Logic.Logic logic)
        {
            _logic = logic;
        }

        public void SetLoginToken(string loginToken)
        {
            _logic.SetLoginToken(loginToken);
        }
    }
}
