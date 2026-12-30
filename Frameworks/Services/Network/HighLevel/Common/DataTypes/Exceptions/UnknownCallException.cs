using System;

namespace Network.Common.DataTypes
{
    public sealed class UnknownCallException : Exception
    {
        public UnknownCallException(ICall call)
            : base("Unknown call")
        {
            Type callType = call.GetType();

            Data["CallType"] = callType.Name;
        }
    }
}
