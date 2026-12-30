using System;

namespace Network.Common.DataTypes
{
    sealed class MethodNotFoundException : Exception
    {
        public MethodNotFoundException(uint methodNameHash)
            : base("Method not found exception")
        {
            Data.Add("MethodNameHash", methodNameHash);
        }
    }
}
