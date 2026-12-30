using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Network.Common
{
    public abstract class BaseEndpoint<TProtocol> : IEndpoint
    {
        public IEnumerable<uint> methodHashes => methods.Keys;

        protected readonly IReadOnlyDictionary<uint, MethodInfo> methods;

        protected BaseEndpoint()
        {
            Type protocolType = typeof(TProtocol);

            if (!protocolType.IsInterface)
            {
                throw new Exception("TProtocol must be an interface")
                {
                    Data =
                    {
                        { "TProtocol", protocolType.FullName }
                    }
                };
            }

            Type type = GetType();

            Type receiverType = protocolType
               .GetInterfaces()
               .FirstOrDefault(i => i.IsGenericType)
              ?.GetGenericArguments()[1];

            if (receiverType == null)
            {
                throw new Exception("TProtocol must be generic type");
            }

            if (!type
               .GetInterfaces()
               .Contains(receiverType))
            {
                throw new Exception($"{type.Name}<TProtocol> must implement TProtocol receiver")
                {
                    Data =
                    {
                        { "Type", type.FullName },
                        { "TProtocol", protocolType.FullName }
                    }
                };
            }

            methods = receiverType
               .GetMethods()
               .ToDictionary(methodInfo => Utilities.Network.NetworkHelpers.GetMethodHash<TProtocol>(methodInfo.Name));
        }

        public string GetMethodName(uint hash)
        {
            MethodInfo method = methods[hash];
            return Utilities.Network.NetworkHelpers.GetMethodName<TProtocol>(method.Name);
        }
    }
}
