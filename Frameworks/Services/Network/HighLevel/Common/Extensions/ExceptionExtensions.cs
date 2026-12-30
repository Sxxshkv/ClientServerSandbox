using System;
using Network.Common.DataTypes;

namespace Network.Common.Extensions
{
    public static class ExceptionExtensions
    {
        public static BaseProtocolException ToProtocolException(this Exception target)
        {
            return target as BaseProtocolException ?? new UnexpectedException(target);
        }
    }
}
