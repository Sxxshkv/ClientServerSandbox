namespace Network.Common.DataTypes
{
    public class RequestTimeOutException : BaseProtocolException
    {
        public RequestTimeOutException()
            : base("Request time out") { }
    }
}
