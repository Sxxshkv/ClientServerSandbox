using System;

namespace Services.DI
{
    public interface IContainer : IDisposable
    {
        void RegisterFactory<T>(Func<IContainer, T> factory);
        void RegisterInstance<T>(T instance);
        T[] GetRegisteredInstancesAs<T>();
        T Resolve<T>();
    }
}
