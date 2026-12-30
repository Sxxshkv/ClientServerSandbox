using System;
using System.Collections.Generic;
using System.Linq;

namespace Utilities.Network
{
    public static class NetworkHelpers
    {
        public const uint RequestRpcMethodNameHash = 0U;
        public const uint ConnectRpcMethodNameHash = 1U;

        static readonly IReadOnlyDictionary<uint, string> _reservedMethodNames = new Dictionary<uint, string>
        {
            { RequestRpcMethodNameHash, "Request" },
            { ConnectRpcMethodNameHash, "Connect" }
        };

        static readonly Dictionary<string, uint> _methodNameHashMap = new Dictionary<string, uint>();
        static readonly Dictionary<uint, string> _hashMethodNameMap = new Dictionary<uint, string>();

        public static string GetHandlerName<THandlerName>(THandlerName handlerName)
            where THandlerName : Enum
        {
            return $"{typeof(THandlerName).FullName}.{handlerName}";
        }

        public static string GetHandlerName<THandler>()
        {
            return typeof(THandler).FullName;
        }

        public static string GetMethodName<TProtocol>(string methodName)
        {
            return GetMethodName(typeof(TProtocol), methodName);
        }

        public static string GetMethodName(Type protocol, string methodName)
        {
            return $"{protocol.FullName}.{methodName}";
        }

        public static uint GetMethodHash<TProtocol>(string methodName)
        {
            return GetMethodHash(typeof(TProtocol), methodName);
        }

        public static uint GetMethodHash(Type protocol, string methodName)
        {
            string fullName = $"{protocol.FullName}.{methodName}";

            if (_methodNameHashMap.TryGetValue(fullName, out uint methodHash))
            {
                return methodHash;
            }

            Type[] nestedTypes = protocol
               .GetNestedTypes()
               .Where(t => !typeof(IDisconnectCodes).IsAssignableFrom(t))
               .ToArray();

            bool methodNotFound = nestedTypes.Any(t => !Array.Exists(t.GetMethods(), mi => mi.Name == methodName));

            if (methodNotFound)
            {
                throw new Exception("No such method in the protocol")
                {
                    Data =
                    {
                        { "MethodName", methodName },
                        { "Protocol", protocol.FullName }
                    }
                };
            }

            uint hash = Serialization.Crc32.Compute(fullName);

            _methodNameHashMap[fullName] = hash;
            _hashMethodNameMap[hash] = fullName;

            return hash;
        }

        public static string SafeGetMethodNameByHash(uint hash)
        {
            return _reservedMethodNames.TryGetValue(hash, out string result)
                ? result
                : _hashMethodNameMap.TryGetValue(hash, out result)
                    ? result
                    : "<Unknown>";
        }

        public static bool HasMethod(uint hash)
        {
            return _reservedMethodNames.ContainsKey(hash) || _hashMethodNameMap.ContainsKey(hash);
        }
    }
}
