using System.Collections;

namespace Services.Timer
{
    public interface IDelay : IEnumerator
    {
        bool finished { get; }
    }
}
