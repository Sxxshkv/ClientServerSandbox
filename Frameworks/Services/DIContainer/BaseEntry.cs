using System;

namespace Services.DI
{
    abstract class BaseEntry : IEntry
    {
        protected IDisposable _disposable;

        public abstract bool TryGetInstanceAs<T>(out T instance);

        public T Resolve<T>()
        {
            return ((Entry<T>)this).Resolve();
        }

        public void Dispose()
        {
            _disposable?.Dispose();
        }
    }
}
