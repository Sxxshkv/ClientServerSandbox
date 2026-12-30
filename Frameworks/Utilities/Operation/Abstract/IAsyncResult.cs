namespace Utilities.Operation
{
    public interface IAsyncResult<out T>
    {
        T Get();
    }
}
