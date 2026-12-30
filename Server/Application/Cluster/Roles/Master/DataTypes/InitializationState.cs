namespace Cluster.Roles.Master.DataTypes
{
    enum InitializationState
    {
        Undefined = 0,
        PlayersMasterStartAllowed,
        PlayersMasterStarted,
        PlayersMasterHasPlayers,
        PlayerAuthorizationStartAllowed,
        PlayerAuthorizationStarted,
    }
}
