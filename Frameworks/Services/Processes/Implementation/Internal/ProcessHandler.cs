using System;
using System.Collections;
using System.Collections.Generic;

namespace Services.Processes.Internal
{
    interface IProcessorForHandler
    {
        void InterruptProcess(Process process);
    }

    class ProcessHandler : IProcessHandler
    {
        public ProcessState state => _process.state;
        public ProcessFinishReason finishReason => _process.finishReason;
        public Exception exception => _process.exception;

        readonly Process _process;
        readonly IProcessorForHandler _processor;

        public ProcessHandler(Process process, IProcessorForHandler processor)
        {
            _process = process;
            _processor = processor;
        }

        public IEnumerable<IEnumerator> GetEnumeratorsStack()
        {
            return _process.enumeratorsStack;
        }

        public void Interrupt()
        {
            _processor.InterruptProcess(_process);
        }
    }
}
