using System;

namespace Services.DI
{
    public interface IEntry : IDisposable
    {
        public T Resolve<T>();
        public bool TryGetInstanceAs<T>(out T instance);
    }
}
