using System;

namespace Services.ExceptionHandler
{
    public interface IExceptionHandler
    {
        void OnException(Exception exception);
    }
}
