using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Utilities.Operation.Extensions
{
    public static class Extensions
    {
        public static IEnumerator WaitFinishedProcess(this IOperation asyncOperation)
        {
            while (!asyncOperation.isFinished)
            {
                yield return null;
            }
        }

        public static IEnumerator WaitAllFinishedProcesses(this IEnumerable<IOperation> asyncOperations)
        {
            IOperation[] operations = asyncOperations.ToArray();

            while (Array.Exists(operations, operation => !operation.isFinished))
            {
                yield return null;
            }
        }
    }
}
