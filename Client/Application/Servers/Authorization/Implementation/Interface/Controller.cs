using Common.Protocols.Authorization;
using Services.DI;
using Services.Processes;
using Utilities.Operation;

namespace Client.Servers.Authorization.Interface
{
    class Controller : IController
    {
        readonly ParallelProcessor _parallelProcessor;
        readonly Logic.Login _login;
        readonly Logic.Registration _registration;

        public Controller(IContainer diContainer, Logic.Login login, Logic.Registration registration)
        {
            _parallelProcessor = diContainer.Resolve<ParallelProcessor>();
            _login = login;
            _registration = registration;
        }

        public IOperation<PlayerServerClientInfo> Register()
        {
            var operation = new Operation<PlayerServerClientInfo>();

            _parallelProcessor.StartProcess(() => _registration.Process(operation), operation.SetException);

            return operation;
        }

        public IOperation<PlayerServerClientInfo> Login()
        {
            var operation = new Operation<PlayerServerClientInfo>();

            _parallelProcessor.StartProcess(() => _login.Process(operation), operation.SetException);

            return operation;
        }
    }
}
