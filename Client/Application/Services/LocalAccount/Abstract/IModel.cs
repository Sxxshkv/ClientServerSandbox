namespace Client.Services.LocalAccount
{
    public interface IModel
    {
        bool isRegistered { get; }
        string loginToken { get; }
        string publicPlayerId { get; }
    }
}
