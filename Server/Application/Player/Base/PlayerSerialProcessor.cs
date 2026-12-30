using Services.Processes;

namespace Player
{
    public class PlayerSerialProcessor : SerialProcessor
    {
        public PlayerSerialProcessor(IProcessorDriver processorDriver,
            IDefaultExceptionHandler defaultExceptionHandler = null)
            : base(processorDriver, defaultExceptionHandler) { }
    }
}
