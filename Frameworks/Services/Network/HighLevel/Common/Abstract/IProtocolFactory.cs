using System;
using System.Reflection.Emit;

namespace Network.Common
{
    public interface ISenderFactory
    {
        Type protocolType { get; }

        Type Create(Type senderType, ModuleBuilder moduleBuilder, bool reliable);
    }
}
