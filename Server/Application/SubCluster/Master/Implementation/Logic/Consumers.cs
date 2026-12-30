namespace SubCluster.Master.Logic
{
    class Consumers
    {
        readonly Data.ConsumersRepository _consumersRepository;

        public Consumers(Data.ConsumersRepository consumersRepository)
        {
            _consumersRepository = consumersRepository;
        }

        public string AddConsumer(long consumerId, string workerId)
        {
            string sessionToken = Guid.Guid.Generate();

            _consumersRepository.Add(new Data.Consumer(consumerId, sessionToken, workerId));

            return sessionToken;
        }

        public void RemoveConsumer(string sessionToken)
        {
            Data.Consumer consumer = _consumersRepository.Find(sessionToken);

            _consumersRepository.Remove(consumer);
        }

        public void RemoveAllForWorker(string workerId)
        {
            _consumersRepository.RemoveAll(c => c.workerId == workerId);
        }
    }
}
