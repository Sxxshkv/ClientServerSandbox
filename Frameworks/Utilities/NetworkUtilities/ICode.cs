using System;

namespace Utilities.Network
{
    public interface ICode : IEquatable<ICode>
    {
        byte value { get; }
    }
}
