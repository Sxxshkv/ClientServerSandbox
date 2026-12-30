using System;
using System.Reflection;

namespace Services.Processes.Internal
{
    static class ExceptionExtension
    {
        public static void AppendStackTrace(this Exception target, string stackTrace)
        {
            string fullStackTrace = $"{target.StackTrace}\n{stackTrace}";

            typeof(Exception).GetField("_stackTraceString", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(
                target,
                fullStackTrace
            );
        }
    }
}
