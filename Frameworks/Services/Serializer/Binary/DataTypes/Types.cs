using System;
using System.Collections;
using System.Collections.Generic;

namespace Services.Serializer.Binary
{
    public static class Types
    {
        public static readonly Type BoolType = typeof(bool);
        public static readonly Type CharType = typeof(char);
        public static readonly Type DecimalType = typeof(decimal);
        public static readonly Type DoubleType = typeof(double);
        public static readonly Type IntType = typeof(int);
        public static readonly Type LongType = typeof(long);
        public static readonly Type ShortType = typeof(short);
        public static readonly Type SByteType = typeof(sbyte);
        public static readonly Type ByteType = typeof(byte);
        public static readonly Type FloatType = typeof(float);
        public static readonly Type UShortType = typeof(ushort);
        public static readonly Type UIntType = typeof(uint);
        public static readonly Type ULongType = typeof(ulong);
        public static readonly Type TimeSpanType = typeof(TimeSpan);
        public static readonly Type DateTimeType = typeof(DateTime);
        public static readonly Type StringType = typeof(string);
        public static readonly Type ArrayType = typeof(Array);
        public static readonly Type ExceptionType = typeof(Exception);
        public static readonly Type IDictionaryType = typeof(IDictionary);
        public static readonly Type ICollectionType = typeof(ICollection);
        public static readonly string GenericCollectionTypeName = typeof(ICollection<>).FullName;
    }
}
