using System;

namespace Network.ExceptionLogger
{
    public interface IExceptionLogger
    {
        void Log(Exception exception);
    }
}
