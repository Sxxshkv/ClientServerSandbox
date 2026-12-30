using System.Collections.Generic;

namespace Utilities.Serialization
{
    public static class Config
    {
        public static readonly Dictionary<string, string[]> NetworkSerializationForbiddenTypeNamePrefixes =
            new Dictionary<string, string[]>
            {
                { "Microsoft", null },
                { "System.Xml", null },
                { "Mono.", null },
                { "System.Security", null },
                {
                    "System.Runtime", new[]
                    {
                        "System.RuntimeType"
                    }
                },
                { "JetBrains", null },
                { "SharpCompress", null },
                { "nunit", null },
                { "System.Threading", null },
                { "System.Memory", null },
                { "System.Buffers", null },
                { "System.Net", null },
                { "System.CodeDom", null },
                { "System.Diagnostics", null },
                { "System.ComponentModel", null },
                { "DnsClient", null },
                { "ZstdSharp", null },
                { "System.ServiceModel.Internals", null },
                { "System.Configuration", null }
            };
    }
}
