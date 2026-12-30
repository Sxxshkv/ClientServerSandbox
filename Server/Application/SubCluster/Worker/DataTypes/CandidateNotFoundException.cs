using System;

namespace SubCluster.Worker
{
    public sealed class CandidateNotFoundException : Exception
    {
        internal CandidateNotFoundException()
            : base("Candidate was not found") { }
    }
}
