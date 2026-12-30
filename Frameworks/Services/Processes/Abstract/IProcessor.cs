using System;
using System.Collections;

namespace Services.Processes
{
    public interface IProcessor
    {
        IProcessHandler StartProcess(Func<IEnumerator> enumeratorFunc, Action<Exception> onException);
    }
}
