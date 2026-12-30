using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace Services.Serializer.Binary
{
    class Writer : IWriter
    {
        readonly TypesFieldsCache _typesFieldsCache;
        readonly Dictionary<Type, uint> _typesMap;

        public Writer(TypesFieldsCache typesFieldsCache, Dictionary<Type, uint> typesMap)
        {
            _typesFieldsCache = typesFieldsCache;
            _typesMap = typesMap;
        }

        public void WriteObject(object @object, BinaryWriter writer)
        {
            if (@object == null)
            {
                writer.Write(Constants.Null);
                return;
            }

            writer.Write(Constants.NotNull);
            Type type = @object.GetType();
            WriteType(type, writer);
            WriteValue(@object, writer);
        }

        void WriteType(Type type, BinaryWriter writer)
        {
            if (type.IsArray)
            {
                WriteType(Types.ArrayType, writer);
                WriteType(type.GetElementType(), writer);
                return;
            }

            if (type.IsGenericType)
            {
                WriteGenericType(type, writer);
                return;
            }

            if (!_typesMap.ContainsKey(type))
            {
                throw new Exception("Unknown type")
                {
                    Data =
                    {
                        { "Type", type.FullName }
                    }
                };
            }

            uint typeHash = _typesMap[type];
            writer.Write(typeHash);
        }

        void WriteGenericType(Type type, BinaryWriter writer)
        {
            Type genericType = type.GetGenericTypeDefinition();

            if (!_typesMap.ContainsKey(genericType))
            {
                throw new Exception("Unknown type")
                {
                    Data =
                    {
                        { "Type", type.FullName }
                    }
                };
            }

            writer.Write(_typesMap[genericType]);

            foreach (Type genericTypeArgument in type.GenericTypeArguments)
            {
                WriteType(genericTypeArgument, writer);
            }
        }

        void WriteValue(object @object, BinaryWriter writer)
        {
            Type type = @object.GetType();

            if (type.IsPrimitive)
            {
                WritePrimitive(@object, writer);
                return;
            }

            if (type == Types.StringType)
            {
                WriteString((string)@object, writer);
                return;
            }

            if (type == Types.DateTimeType)
            {
                WritePrimitive(((DateTime)@object).Ticks, writer);
                return;
            }

            if (type == Types.TimeSpanType)
            {
                WritePrimitive(((TimeSpan)@object).Ticks, writer);
                return;
            }

            if (type == Types.DecimalType)
            {
                writer.Write((decimal)@object);
                return;
            }

            if (@object is Exception exception)
            {
                WriteObject(exception.Message, writer);
                WriteObject(exception.Data, writer);
                WriteObject(exception.InnerException, writer);
                WriteUnknown(@object, writer);
                return;
            }

            if (type.IsEnum)
            {
                Type underlyingType = Enum.GetUnderlyingType(type);
                object convertedEnum = Convert.ChangeType(@object, underlyingType);

                WriteValue(convertedEnum, writer);

                return;
            }

            if (Types.IDictionaryType.IsAssignableFrom(type))
            {
                WriteDictionary((IDictionary)@object, writer);
                return;
            }

            if (type.IsArray)
            {
                WriteArray((ICollection)@object, writer);
                return;
            }

            if (type.GetInterface(Types.GenericCollectionTypeName) != null)
            {
                WriteGenericCollection((IEnumerable)@object, writer);
                return;
            }

            if (Types.ICollectionType.IsAssignableFrom(type))
            {
                throw new Exception("Collection type serialization is not supported")
                {
                    Data =
                    {
                        { "CollectionType", type.FullName }
                    }
                };
            }

            WriteUnknown(@object, writer);
        }

        void WritePrimitive(object @object, BinaryWriter writer)
        {
            Type type = @object.GetType();

            if (!type.IsPrimitive)
            {
                throw new Exception("Type is not primitive")
                {
                    Data =
                    {
                        { "Type", type.FullName }
                    }
                };
            }

            switch (@object)
            {
                case bool value:
                    writer.Write(value);
                    break;

                case char value:
                    writer.Write(value);
                    break;

                case double value:
                    writer.Write(value);
                    break;

                case short value:
                    writer.Write(value);
                    break;

                case int value:
                    writer.Write(value);
                    break;

                case long value:
                    writer.Write(value);
                    break;

                case sbyte value:
                    writer.Write(value);
                    break;

                case byte value:
                    writer.Write(value);
                    break;

                case float value:
                    writer.Write(value);
                    break;

                case ushort value:
                    writer.Write(value);
                    break;

                case uint value:
                    writer.Write(value);
                    break;

                case ulong value:
                    writer.Write(value);
                    break;

                default:
                    throw new Exception("Unknown primitive type")
                    {
                        Data =
                        {
                            { "Type", type.FullName }
                        }
                    };
            }
        }

        void WriteString(string @string, BinaryWriter writer)
        {
            writer.Write(@string);
        }

        void WriteDictionary(IDictionary dictionary, BinaryWriter writer)
        {
            WritePrimitive(dictionary.Count, writer);

            foreach (DictionaryEntry kv in dictionary)
            {
                WriteObject(kv.Key, writer);
                WriteObject(kv.Value, writer);
            }
        }

        void WriteArray(ICollection array, BinaryWriter writer)
        {
            WritePrimitive(array.Count, writer);

            Type elementType = array
               .GetType()
               .GetElementType();

            if (elementType.IsPrimitive)
            {
                foreach (object element in array)
                {
                    WritePrimitive(element, writer);
                }
            }
            else
            {
                foreach (object element in array)
                {
                    WriteObject(element, writer);
                }
            }
        }

        void WriteGenericCollection(IEnumerable genericCollection, BinaryWriter writer)
        {
            Type type = genericCollection.GetType();

            WritePrimitive(type.GetProperty(nameof(ICollection<object>.Count))!.GetValue(genericCollection), writer);

            foreach (object element in genericCollection)
            {
                WriteObject(element, writer);
            }
        }

        void WriteUnknown(object customObject, BinaryWriter writer)
        {
            Type type = customObject.GetType();

            foreach (FieldInfo field in _typesFieldsCache.GetSerializableInstanceFields(type))
            {
                WriteObject(field.GetValue(customObject), writer);
            }
        }
    }
}
