using System;
using System.Collections;
using System.Collections.Generic;

namespace Services.Processes
{
    public enum ProcessState
    {
        WaitUntilStarted,
        Started,
        Finished
    }

    public enum ProcessFinishReason
    {
        Undefined,
        Succeeded,
        Interrupted,
        Exception
    }

    public interface IStackProvider
    {
        IEnumerable<IEnumerator> GetEnumeratorsStack();
    }

    public interface IProcessHandler : IStackProvider
    {
        ProcessState state { get; }
        ProcessFinishReason finishReason { get; }
        Exception exception { get; }

        void Interrupt();
    }
}
