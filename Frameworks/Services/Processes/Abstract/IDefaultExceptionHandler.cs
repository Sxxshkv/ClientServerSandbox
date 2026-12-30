using System;

// This wrapper on top of IEnumerator's allows to catch exceptions inside them.
// UnityEngine.CustomYieldInstruction: WaitForSeconds etc - will not work.
// They make all codebase dependent on UnityEngine.
// Therefore, to wait for a certain condition (predicate or time), you should use simple code:
//
// while (predicate)
//     yield return null;
//

namespace Services.Processes
{
    public interface IDefaultExceptionHandler
    {
        void OnException(Exception exception);
    }
}
