namespace Client.Services.LocalAccount
{
    public class Component
    {
        public IModel model => _model;
        public IController controller => _controller;

        readonly IModel _model;
        readonly IController _controller;

        public Component()
        {
            var repository = new Data.Repository();

            var logic = new Logic.Logic(repository);

            var model = new Interface.Model(repository);
            var controller = new Interface.Controller(logic);

            _model = model;
            _controller = controller;
        }
    }
}
