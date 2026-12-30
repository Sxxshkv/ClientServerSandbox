using System;
using System.Collections;
using Services.Processes;

namespace SubCluster.Worker
{
    public abstract class BaseConsumer
    {
        public abstract ConsumerState state { get; }
        public abstract long id { get; }
        public abstract DateTime creationUtc { get; }
    }

    public abstract class BaseConsumer<TInitContext, TDeinitContext> : BaseConsumer
    {
        public event Action onStateChanged;

        public override ConsumerState state => _stateMachine.currentState;
        public override long id => _id;
        public override DateTime creationUtc => _creationUtc;
        public TDeinitContext deinitContext => _deinitContext;

        readonly Logic.StateMachine<ConsumerState> _stateMachine;
        readonly ParallelProcessor _stateTransitionsProcessor;
        readonly IDefaultExceptionHandler _defaultExceptionHandler;
        readonly long _id;
        readonly DateTime _creationUtc;
        TDeinitContext _deinitContext;

        protected BaseConsumer(ParallelProcessor stateTransitionsProcessor,
            IDefaultExceptionHandler defaultExceptionHandler, long id, DateTime creationUtc)
        {
            _stateTransitionsProcessor = stateTransitionsProcessor;
            _defaultExceptionHandler = defaultExceptionHandler;
            _id = id;
            _creationUtc = creationUtc;

            _stateMachine = new Logic.StateMachine<ConsumerState>(
                Data.Constants.ConsumerStatesAllowedTransitions,
                ConsumerState.InitNotStarted
            );

            _stateMachine.onStateChanged += OnStateChanged;
        }

        protected abstract IEnumerator InitingProcessInternal(TInitContext initContext);
        protected abstract IEnumerator DeinitingProcessInternal(TDeinitContext deinitContext);

        internal void StartInit(TInitContext initContext)
        {
            _stateMachine.SetState(ConsumerState.Initing);

            _stateTransitionsProcessor.StartProcess(
                () => InitingProcess(initContext),
                _defaultExceptionHandler.OnException
            );
        }

        internal void StartDeinit(TDeinitContext deinitContext)
        {
            _deinitContext = deinitContext;

            _stateMachine.SetState(ConsumerState.Deiniting);

            _stateTransitionsProcessor.InterruptAllProcesses();

            _stateTransitionsProcessor.StartProcess(
                () => DeinitingProcess(deinitContext),
                exception =>
                {
                    _stateMachine.SetState(ConsumerState.DeinitFailed);
                    _defaultExceptionHandler.OnException(exception);
                }
            );
        }

        void OnStateChanged()
        {
            onStateChanged?.Invoke();
        }

        IEnumerator InitingProcess(TInitContext initContext)
        {
            yield return InitingProcessInternal(initContext);

            _stateMachine.SetState(ConsumerState.Inited);
        }

        IEnumerator DeinitingProcess(TDeinitContext deinitContext)
        {
            yield return DeinitingProcessInternal(deinitContext);

            _stateMachine.SetState(ConsumerState.Deinited);
        }
    }
}
