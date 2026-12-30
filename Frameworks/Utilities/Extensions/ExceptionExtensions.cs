using System;
using System.Runtime.ExceptionServices;

namespace Utilities.Extentions
{
    public static class ExceptionExtension
    {
        public static string GetMessageOrType(this Exception target)
        {
            return string.IsNullOrEmpty(target.Message)
                ? target.GetType()
                   .Name
                : target.Message;
        }

        public static void Rethrow(this Exception exception)
        {
            ExceptionDispatchInfo
               .Capture(exception)
               .Throw();
        }
    }
}
