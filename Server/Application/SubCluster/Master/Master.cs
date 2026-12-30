namespace SubCluster.Master
{
    public class Master
    {
        public IModel model => _model;
        public IController controller => _controller;

        readonly IModel _model;
        readonly IController _controller;

        public Master(Balancer.ISelector balancerSelector)
        {
            var workersRepository = new Data.WorkersRepository();
            var consumersRepository = new Data.ConsumersRepository();

            var consumers = new Logic.Consumers(consumersRepository);
            var workers = new Logic.Workers(workersRepository, consumers, balancerSelector);

            var model = new Interface.Model(workersRepository, consumersRepository, workers);
            var controller = new Interface.Controller(workers, consumers);

            _model = model;
            _controller = controller;
        }
    }
}
