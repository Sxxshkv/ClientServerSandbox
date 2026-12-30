using System.Collections;

namespace Services.Processes
{
    public interface IProcessorDriver
    {
        int activeEnumeratorsCount { get; }
        internal void Execute(IEnumerator enumerator);
    }
}
