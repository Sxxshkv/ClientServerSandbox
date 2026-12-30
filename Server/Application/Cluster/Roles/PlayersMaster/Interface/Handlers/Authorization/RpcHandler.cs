using System.Collections;
using Cluster.Protocols.PlayersMaster.Authorization;
using Network.Common;
using Network.Common.DataTypes;
using Services.Processes;
using Utilities.Operation;

namespace Cluster.Roles.PlayersMaster.Interface.Authorization
{
    class RpcHandler
        : BaseRpcHandler<IServer>,
          IServer.IReceiver
    {
        readonly Logic.PlayerAllocator _playerAllocator;

        public RpcHandler(ParallelProcessor parallelProcessor, Logic.PlayerAllocator playerAllocator)
            : base(parallelProcessor)
        {
            _playerAllocator = playerAllocator;
        }

        IEnumerator IServer.IReceiver.AllocatePlayer(RpcResult<PlayerServerInfo> rpcResult, long playerId)
        {
            var asyncResult = new AsyncResult<PlayerServerInfo>();

            yield return _playerAllocator.AllocateProcess(asyncResult, playerId);

            rpcResult.Set(asyncResult.Get());
        }
    }
}
