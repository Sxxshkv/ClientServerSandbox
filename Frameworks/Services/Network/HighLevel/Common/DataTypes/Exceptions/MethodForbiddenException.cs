using System;

namespace Network.Common.DataTypes
{
    sealed class MethodForbiddenException : Exception
    {
        public MethodForbiddenException(uint methodNameHash)
            : base("Rpc method is forbidden")
        {
            Data.Add("MethodNameHash", methodNameHash);
        }
    }
}
