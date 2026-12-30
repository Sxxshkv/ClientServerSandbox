using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Utilities.Serialization;

namespace Services.Serializer.Binary
{
    public class Serializer
    {
        public MemoryStream cache => _cache;

        readonly Dictionary<string, string[]> _forbiddenTypeNamesPrefixes;
        readonly MemoryStream _cache;
        readonly IReader _reader;
        readonly IWriter _writer;
        readonly Dictionary<uint, Type> _hashesTypesMap;
        readonly Dictionary<Type, uint> _writerTypesMap;

        public Serializer(Dictionary<string, string[]> forbiddenTypeNamesPrefixes)
        {
            var cache = new MemoryStream(16 * 1024);

            var typesFieldsCache = new TypesFieldsCache();

            var hashesTypesMap = new Dictionary<uint, Type>();
            var writerTypesMap = new Dictionary<Type, uint>();

            var reader = new Reader(typesFieldsCache, hashesTypesMap);
            var writer = new Writer(typesFieldsCache, writerTypesMap);

            _forbiddenTypeNamesPrefixes = forbiddenTypeNamesPrefixes;
            _cache = cache;
            _reader = reader;
            _writer = writer;
            _hashesTypesMap = hashesTypesMap;
            _writerTypesMap = writerTypesMap;
        }

        public void LoadTypeHashes()
        {
            _hashesTypesMap.Clear();
            _writerTypesMap.Clear();

            Dictionary<string, Type> typeNames =
                LoadTypes(_forbiddenTypeNamesPrefixes ?? new Dictionary<string, string[]>());

            foreach (KeyValuePair<string, Type> kv in typeNames)
            {
                string typeName = kv.Key;
                Type type = kv.Value;

                uint hash = Crc32.Compute(typeName);

                _hashesTypesMap.Add(hash, type);
                _writerTypesMap.Add(type, hash);
            }
        }

        public bool TryGetTypeByHash(uint hash, out Type type)
        {
            return _hashesTypesMap.TryGetValue(hash, out type);
        }

        public void ClearSerializationCache()
        {
            _cache.SetLength(0);
        }

        public object ReadObject(BinaryReader binaryReader)
        {
            return _reader.ReadObject(binaryReader);
        }

        public void WriteObject(object @object, BinaryWriter writer)
        {
            _writer.WriteObject(@object, writer);
        }

        Dictionary<string, Type> LoadTypes(Dictionary<string, string[]> forbiddenTypeNamesPrefixes)
        {
            var allowedAssemblies = new List<Assembly>();

            List<Assembly> allDomainAssemblies = AppDomain
               .CurrentDomain
               .GetAssemblies()
               .ToList();

            Assembly assemblies = Assembly.Load("PlayerProtocols");

            allDomainAssemblies.Add(assemblies);

            IEnumerable<string> forbiddenPrefixes = forbiddenTypeNamesPrefixes.Keys;

            foreach (Assembly assembly in allDomainAssemblies)
            {
                string assemblyName = assembly.GetName()
                   .Name;

                if (!forbiddenPrefixes.Any(assemblyName.StartsWith))
                {
                    allowedAssemblies.Add(assembly);
                }
            }

            IEnumerable<Type> allAllowedAssembliesTypes = allowedAssemblies.SelectMany(assembly => assembly.GetTypes());
            var typeNames = new Dictionary<string, Type>();

            foreach (Type allowedType in allAllowedAssembliesTypes)
            {
                string typeName = allowedType.FullName;

                if (!string.IsNullOrEmpty(typeName))
                {
                    bool pass = true;

                    foreach (KeyValuePair<string, string[]> kv in forbiddenTypeNamesPrefixes)
                    {
                        string forbiddenPrefix = kv.Key;

                        if (typeName.StartsWith(forbiddenPrefix))
                        {
                            string[] allowedPrefixes = kv.Value;

                            if (allowedPrefixes == null
                             || !allowedPrefixes.Any(typeName.StartsWith))
                            {
                                pass = false;
                                break;
                            }
                        }
                    }

                    if (pass)
                    {
                        typeNames[typeName] = allowedType;
                    }
                }
            }

            return typeNames;
        }
    }
}
