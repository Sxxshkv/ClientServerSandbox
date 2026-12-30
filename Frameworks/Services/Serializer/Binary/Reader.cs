using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;

namespace Services.Serializer.Binary
{
    class Reader : IReader
    {
        static readonly FieldInfo ExceptionMessageField = Types.ExceptionType.GetField(
            "_message",
            BindingFlags.Instance | BindingFlags.NonPublic
        );

        static readonly FieldInfo ExceptionDataField = Types.ExceptionType.GetField(
            "_data",
            BindingFlags.Instance | BindingFlags.NonPublic
        );

        static readonly FieldInfo ExceptionInnerField = Types.ExceptionType.GetField(
            "_innerException",
            BindingFlags.Instance | BindingFlags.NonPublic
        );

        readonly Dictionary<uint, Type> _typesMap;
        readonly TypesFieldsCache _typesFieldsCache;
        readonly DeserializationHistory _deserializationHistory;

        public Reader(TypesFieldsCache typesFieldsCache, Dictionary<uint, Type> typesMap)
        {
            _typesFieldsCache = typesFieldsCache;
            _typesMap = typesMap;
            _deserializationHistory = new DeserializationHistory();
        }

        object IReader.ReadObject(BinaryReader reader)
        {
            try
            {
                return ReadObjectInternal(reader);
            }
            catch (Exception e)
            {
                e.Data["LatestDeserializedTypes"] = _deserializationHistory.messages;
                throw;
            }
        }

        object ReadObjectInternal(BinaryReader reader)
        {
            byte isNull = reader.ReadByte();

            switch (isNull)
            {
                case Constants.Null:
                    _deserializationHistory.LogNull();
                    return null;

                case Constants.NotNull:
                    break;

                default:
                    throw new Exception("Unknown 'is object null' value")
                    {
                        Data =
                        {
                            { "Value", isNull }
                        }
                    };
            }

            Type type = ReadType(reader);
            _deserializationHistory.LogType(type);

            return ReadValue(type, reader);
        }

        object ReadValue(Type type, BinaryReader reader)
        {
            if (type.IsPrimitive)
            {
                return ReadPrimitive(type, reader);
            }

            if (type == Types.StringType)
            {
                return ReadString(reader);
            }

            if (type == Types.DateTimeType)
            {
                return new DateTime((long)ReadPrimitive(Types.LongType, reader), DateTimeKind.Utc);
            }

            if (type == Types.TimeSpanType)
            {
                return new TimeSpan((long)ReadPrimitive(Types.LongType, reader));
            }

            if (type == Types.DecimalType)
            {
                return reader.ReadDecimal();
            }

            if (type == Types.ExceptionType
             || type.IsSubclassOf(Types.ExceptionType))
            {
                return ReadException(type, reader);
            }

            if (type.IsEnum)
            {
                return ReadEnum(type, reader);
            }

            if (Types.IDictionaryType.IsAssignableFrom(type))
            {
                return ReadDictionary(type, reader);
            }

            if (type.IsArray
             || type == Types.ArrayType)
            {
                return ReadArray(type, type.GetElementType(), reader);
            }

            if (type.GetInterface(Types.GenericCollectionTypeName) != null)
            {
                return ReadGenericCollection(type, reader);
            }

            if (Types.ICollectionType.IsAssignableFrom(type))
            {
                throw new Exception("Collection type deserialization is not supported")
                {
                    Data =
                    {
                        { "CollectionType", type.FullName }
                    }
                };
            }

            return ReadCustom(type, reader);
        }

        object ReadException(Type type, BinaryReader reader)
        {
            object message = ReadObjectInternal(reader);
            object data = ReadObjectInternal(reader);
            object innerException = ReadObjectInternal(reader);

            object exception = ReadCustom(type, reader);

            ExceptionMessageField.SetValue(exception, message);
            ExceptionDataField.SetValue(exception, data);
            ExceptionInnerField.SetValue(exception, innerException);

            return exception;
        }

        Type ReadType(BinaryReader reader)
        {
            uint typeHash = reader.ReadUInt32();
            Type type = _typesMap[typeHash];

            if (type == Types.ArrayType)
            {
                Type elementType = ReadType(reader);
                return elementType.MakeArrayType();
            }

            if (type.IsGenericType)
            {
                int typeArgumentsCount = type.GetGenericArguments()
                   .Length;

                var typeArguments = new Type[typeArgumentsCount];

                for (int i = 0; i < typeArgumentsCount; i++)
                {
                    typeArguments[i] = ReadType(reader);
                }

                return type.MakeGenericType(typeArguments);
            }

            return type;
        }

        object ReadPrimitive(Type type, BinaryReader reader)
        {
            if (type == Types.BoolType)
            {
                return reader.ReadBoolean();
            }

            if (type == Types.CharType)
            {
                return reader.ReadChar();
            }

            if (type == Types.DoubleType)
            {
                return reader.ReadDouble();
            }

            if (type == Types.ShortType)
            {
                return reader.ReadInt16();
            }

            if (type == Types.IntType)
            {
                return reader.ReadInt32();
            }

            if (type == Types.LongType)
            {
                return reader.ReadInt64();
            }

            if (type == Types.SByteType)
            {
                return reader.ReadSByte();
            }

            if (type == Types.ByteType)
            {
                return reader.ReadByte();
            }

            if (type == Types.FloatType)
            {
                return reader.ReadSingle();
            }

            if (type == Types.UShortType)
            {
                return reader.ReadUInt16();
            }

            if (type == Types.UIntType)
            {
                return reader.ReadUInt32();
            }

            if (type == Types.ULongType)
            {
                return reader.ReadUInt64();
            }

            throw new Exception("Unknown primitive type")
            {
                Data =
                {
                    { "Type", type.FullName }
                }
            };
        }

        string ReadString(BinaryReader reader)
        {
            return reader.ReadString();
        }

        object ReadEnum(Type type, BinaryReader reader)
        {
            Type underlyingType = Enum.GetUnderlyingType(type);
            object value = ReadValue(underlyingType, reader);

            return Enum.ToObject(type, value);
        }

        IDictionary ReadDictionary(Type type, BinaryReader reader)
        {
            var dictionary = (IDictionary)Activator.CreateInstance(type);

            int count = reader.ReadInt32();

            for (int i = 0; i < count; i++)
            {
                object key = ReadObjectInternal(reader);
                object value = ReadObjectInternal(reader);
                dictionary.Add(key, value);
            }

            return dictionary;
        }

        object ReadArray(Type type, Type elementType, BinaryReader reader)
        {
            int count = reader.ReadInt32();
            var array = Array.CreateInstance(elementType, count);

            if (elementType.IsPrimitive)
            {
                for (int i = 0; i < count; i++)
                {
                    object element = ReadPrimitive(elementType, reader);
                    array.SetValue(element, i);
                }
            }
            else
            {
                _deserializationHistory.LogArrayCount(count);

                for (int i = 0; i < count; i++)
                {
                    object element = ReadObjectInternal(reader);
                    array.SetValue(element, i);
                }
            }

            return Convert.ChangeType(array, type);
        }

        object ReadGenericCollection(Type type, BinaryReader reader)
        {
            int count = reader.ReadInt32();
            object collection = Activator.CreateInstance(type);

            for (int i = 0; i < count; i++)
            {
                type.GetMethod("Add")!.Invoke(
                    collection,
                    new[]
                    {
                        ReadObjectInternal(reader)
                    }
                );
            }

            return collection;
        }

        object ReadCustom(Type type, BinaryReader reader)
        {
            object result = FormatterServices.GetUninitializedObject(type);

            foreach (FieldInfo field in _typesFieldsCache.GetSerializableInstanceFields(type))
            {
                _deserializationHistory.LogField(field);
                field.SetValue(result, ReadObjectInternal(reader));
            }

            return result;
        }
    }
}
