using System;

namespace Cluster.Roles.Master.DataTypes
{
    sealed class InvalidInitializationStateOrder : Exception
    {
        public InvalidInitializationStateOrder(InitializationState nextState, InitializationState currentState)
            : base("State has already been reached")
        {
            Data["NextState"] = nextState.ToString();
            Data["CurrentState"] = currentState.ToString();
        }
    }
}
