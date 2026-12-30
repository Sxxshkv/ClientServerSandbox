using System;

namespace Network.Common
{
    public interface IExceptionHandler
    {
        void OnException(Exception exception);
    }
}
