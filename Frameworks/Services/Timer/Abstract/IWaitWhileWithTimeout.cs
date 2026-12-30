using System.Collections;

namespace Services.Timer
{
    public interface IWaitWhileWithTimeout : IEnumerator
    {
        bool done { get; }
        bool timeout { get; }
    }
}
