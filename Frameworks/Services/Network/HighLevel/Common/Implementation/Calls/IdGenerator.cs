namespace Network.Common.Calls
{
    class IdGenerator
    {
        int _lastAsyncMessageId;

        public IdGenerator()
        {
            _lastAsyncMessageId = 0;
        }

        public int Next()
        {
            unchecked
            {
                return _lastAsyncMessageId++;
            }
        }
    }
}
