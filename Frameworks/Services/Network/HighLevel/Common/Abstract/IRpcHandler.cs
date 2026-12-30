using System.Collections.Generic;
using Utilities.Operation;

namespace Network.Common
{
    public interface IRpcHandler : IEndpoint
    {
        IOperation<object> ExecuteMethodWithResult(uint methodNameHash, List<object> args);
        IOperation ExecuteVoidMethod(uint methodNameHash, List<object> args);
        void ExecuteSyncVoidMethod(uint methodNameHash, List<object> args);
    }
}
