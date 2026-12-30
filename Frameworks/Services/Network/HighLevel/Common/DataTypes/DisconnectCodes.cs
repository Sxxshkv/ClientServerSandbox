using System;
using System.Collections.Generic;
using Utilities.Network;

namespace Network.Common.DataTypes
{
    // ReSharper disable once StaticMemberInGenericType
    public abstract class DisconnectCodesDeclaration<T> : IDisconnectCodes
        where T : DisconnectCodesDeclaration<T> // separate codes for different classes
    {
        public class Code : ICode
        {
            public byte value => _value;

            static readonly HashSet<byte> _values;
            readonly byte _value;

            static Code()
            {
                _values = new HashSet<byte>();
            }

            Code(byte value)
            {
                if (!_values.Add(value))
                {
                    throw new DuplicatedDisconnectCodeException(value);
                }

                _value = value;
            }

            public bool Equals(ICode other)
            {
                return other is Code code && code._value == _value;
            }

            public override bool Equals(object obj)
            {
                return obj is ICode code && Equals(code);
            }

            public override int GetHashCode()
            {
                Type type = GetType();
                int typeHashCode = type.GetHashCode();

                return typeHashCode ^ _value.GetHashCode();
            }

            public static implicit operator byte(Code c)
            {
                return c._value;
            }

            public static implicit operator Code(byte value)
            {
                return new Code(value);
            }
        }
    }

    public abstract class BaseDisconnectCodes<T> : DisconnectCodesDeclaration<T>
        where T : BaseDisconnectCodes<T>
    {
        public static readonly Code NoError = 0;
        public static readonly Code ServerShutdown = 1;
        public static readonly Code InternalError = 2;
    }

    public class DefaultDisconnectCodes : BaseDisconnectCodes<DefaultDisconnectCodes> { }
}
