using System.Collections;
using Cluster.Protocols.PlayersMaster.Authorization;
using Cluster.Protocols.PlayersMaster.Players;
using Utilities.Extentions;
using Utilities.Operation;
using Utilities.Operation.Extensions;

namespace Cluster.Roles.PlayersMaster.Logic
{
    class PlayerAllocator
    {
        readonly SubCluster.Master.Master _subClusterMaster;
        readonly Data.PlayerLocks _playerLocks;

        public PlayerAllocator(SubCluster.Master.Master subClusterMaster, Data.PlayerLocks playerLocks)
        {
            _subClusterMaster = subClusterMaster;
            _playerLocks = playerLocks;
        }

        public IEnumerator AllocateProcess(AsyncResult<PlayerServerInfo> result, long playerId)
        {
            Data.PlayerLocks.Handler lockHandler = null;

            try
            {
                try
                {
                    lockHandler = _playerLocks.Lock(playerId);
                }
                catch
                {
                    throw new PlayerLockedException();
                }

                string workerId = _subClusterMaster.model.GetBestWorker();
                string sessionToken = _subClusterMaster.controller.AddConsumer(playerId, workerId);
                SubCluster.Master.WorkerInfo worker = _subClusterMaster.model.GetWorkerInfo(workerId);

                var rpcSender = (IClient.ISender)worker.rpcSender;
                IOperation operation = rpcSender.AllocatePlayer(playerId, sessionToken);

                yield return operation.WaitFinishedProcess();

                if (operation.isFailed)
                {
                    operation.exception.Rethrow();
                    yield break;
                }

                result.Set(
                    new PlayerServerInfo
                    {
                        host = worker.incomingConnectionsHost,
                        sessionToken = sessionToken
                    }
                );
            }
            finally
            {
                if (lockHandler != null)
                {
                    _playerLocks.Unlock(lockHandler);
                }
            }
        }
    }
}
