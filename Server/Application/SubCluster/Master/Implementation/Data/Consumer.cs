namespace SubCluster.Master.Data
{
    class Consumer
    {
        public long id => _id;
        public string sessionToken => _sessionToken;
        public string workerId => _workerId;

        readonly long _id;
        readonly string _sessionToken;
        readonly string _workerId;

        public Consumer(long id, string sessionToken, string workerId)
        {
            _id = id;
            _sessionToken = sessionToken;
            _workerId = workerId;
        }
    }
}
