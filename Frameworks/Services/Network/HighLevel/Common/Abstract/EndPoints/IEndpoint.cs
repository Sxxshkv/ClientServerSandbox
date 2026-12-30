using System.Collections.Generic;

namespace Network.Common
{
    public interface IEndpoint
    {
        IEnumerable<uint> methodHashes { get; }

        string GetMethodName(uint hash);
    }
}
