namespace Client.Services.InputMessageContainer
{
    public class Component
    {
        public IReader reader => _controller;
        public IWriter writer => _controller;
        public IModel model => _model;

        readonly Interface.Controller _controller;
        readonly Interface.Model _model;

        public Component()
        {
            var repository = new Data.Repository();

            var controller = new Interface.Controller(repository);
            var model = new Interface.Model(repository);

            _controller = controller;
            _model = model;
        }
    }
}
