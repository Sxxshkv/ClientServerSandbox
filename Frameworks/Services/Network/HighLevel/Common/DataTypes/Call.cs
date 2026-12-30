using System.Collections.Generic;

namespace Network.Common.DataTypes
{
    public interface ICall { }

    public abstract class BaseProcedureCall : ICall
    {
        public uint methodNameHash;
        public List<object> args;
    }

    public class UnreliableProcedureCall : BaseProcedureCall { }

    public class VoidProcedureCall : BaseProcedureCall
    {
        public int id;
    }

    public class ProcedureWithResultCall : BaseProcedureCall
    {
        public int id;
    }

    public class BatchBeginCall : ICall { }
    public class BatchEndCall : ICall { }
}
