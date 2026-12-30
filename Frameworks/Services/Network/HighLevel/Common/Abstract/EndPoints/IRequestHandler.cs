using System.Collections.Generic;
using Utilities.Operation;

namespace Network.Common
{
    public interface IRequestHandler : IEndpoint
    {
        IOperation<object> Execute(uint methodHash, IReadOnlyList<object> args);
    }
}
