using Utilities.Operation;

namespace Network.Common.DataTypes
{
    public interface IRpcResultObjectGetter
    {
        object Get();
    }

    public class RpcResult<T>
        : AsyncResult<T>,
          IRpcResultObjectGetter
    {
        object IRpcResultObjectGetter.Get()
        {
            return Get();
        }
    }
}
