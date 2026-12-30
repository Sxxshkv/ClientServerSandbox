using System;

namespace Services.Network.Client
{
    sealed class UnknownMethodException : Exception
    {
        public UnknownMethodException(uint methodNameHash)
            : base("Unknown method")
        {
            Data.Add("MethodNameHash", methodNameHash);
        }
    }
}
