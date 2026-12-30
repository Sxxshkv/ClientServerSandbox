namespace Player
{
    public interface IOfflineHandler
    {
        void HandleOffline();
    }

    public interface IDeinitializable
    {
        void Deinitialize();
    }
}
