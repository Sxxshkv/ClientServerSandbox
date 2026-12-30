using System;
using System.Collections.Generic;
using System.Reflection;

namespace Services.Serializer.Binary
{
    class TypesFieldsCache
    {
        readonly Dictionary<Type, FieldInfo[]> _cachedFields;

        public TypesFieldsCache()
        {
            _cachedFields = new Dictionary<Type, FieldInfo[]>();
        }

        public FieldInfo[] GetSerializableInstanceFields(Type type)
        {
            BindingFlags bindingFlags = BindingFlags.Public | BindingFlags.Instance;

            if (!_cachedFields.TryGetValue(type, out FieldInfo[] fields))
            {
                fields = _cachedFields[type] = type.GetFields(bindingFlags);
            }

            return fields;
        }
    }
}
