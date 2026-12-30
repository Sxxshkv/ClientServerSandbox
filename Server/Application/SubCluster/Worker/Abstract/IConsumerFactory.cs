using System;

namespace SubCluster.Worker
{
    public interface IConsumerFactory<out TConsumer, in TInitContext, TDeinitContext>
        where TConsumer : BaseConsumer<TInitContext, TDeinitContext>
    {
        TConsumer Create(TInitContext initContext, long id, DateTime creationUtc, string sessionToken);
    }
}
