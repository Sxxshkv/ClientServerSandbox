using System;

namespace Services.DI
{
    class Entry<T> : BaseEntry
    {
        readonly Container _container;
        readonly Func<IContainer, T> _factoryMethod;
        T _instance;

        public Entry(Container container, Func<IContainer, T> factoryMethod)
        {
            _container = container;
            _factoryMethod = factoryMethod;
        }

        public Entry(T value)
        {
            RegisterInstance(value);
        }

        public override bool TryGetInstanceAs<T1>(out T1 instance)
        {
            instance = default(T1);

            if (_instance != null
             && _instance is T1 instance1)
            {
                instance = instance1;

                return true;
            }

            return false;
        }

        public T Resolve()
        {
            if (_instance == null)
            {
                if (_factoryMethod == null)
                {
                    throw new Exception("No factory method provided");
                }

                RegisterInstance(_factoryMethod(_container));
            }

            return _instance;
        }

        void RegisterInstance(T value)
        {
            _instance = value;

            if (_instance is IDisposable disposableInstance)
            {
                _disposable = disposableInstance;
            }
        }
    }
}
