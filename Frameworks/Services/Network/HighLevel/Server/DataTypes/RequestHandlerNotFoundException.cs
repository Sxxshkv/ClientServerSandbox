using System;

namespace Network.Server.DataTypes
{
    public sealed class RequestHandlerNotFoundException : Exception
    {
        internal RequestHandlerNotFoundException(uint requestMethodHash)
            : base("Request handler not found")
        {
            Data.Add("RequestMethodHash", requestMethodHash);
        }
    }
}
