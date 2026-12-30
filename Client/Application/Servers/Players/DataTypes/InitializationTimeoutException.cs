using System;

namespace Client.Servers.Players.DataTypes
{
    sealed class InitializationTimeoutException : Exception
    {
        public InitializationTimeoutException()
            : base("Initialization timeout") { }
    }
}
