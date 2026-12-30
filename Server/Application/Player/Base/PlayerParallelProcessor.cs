using Services.Processes;

namespace Player
{
    public class PlayerParallelProcessor : ParallelProcessor
    {
        public PlayerParallelProcessor(IProcessorDriver processorDriver,
            IDefaultExceptionHandler defaultExceptionHandler = null)
            : base(processorDriver, defaultExceptionHandler) { }
    }
}
