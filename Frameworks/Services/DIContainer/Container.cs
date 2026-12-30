using System;
using System.Collections.Generic;

namespace Services.DI
{
    public class Container : IContainer
    {
        readonly IContainer _parentContainer;
        readonly Dictionary<Type, IEntry> _entriesMap = new();
        readonly HashSet<Type> _resolutionsCache = new();

        public Container(IContainer parentContainer = null)
        {
            _parentContainer = parentContainer;
        }

        public void Dispose()
        {
            foreach (IEntry entry in _entriesMap.Values)
            {
                entry.Dispose();
            }

            _entriesMap.Clear();
            _resolutionsCache.Clear();
        }

        public T[] GetRegisteredInstancesAs<T>()
        {
            var list = new List<T>();

            foreach (IEntry entry in _entriesMap.Values)
            {
                if (entry.TryGetInstanceAs(out T instance))
                {
                    list.Add(instance);
                }
            }

            return list.ToArray();
        }

        public T Resolve<T>()
        {
            Type type = typeof(T);

            if (!_resolutionsCache.Add(type))
            {
                throw new Exception($"DI: Cyclic dependency for Type {type.FullName}");
            }

            try
            {
                if (_entriesMap.TryGetValue(type, out IEntry diEntry))
                {
                    return diEntry.Resolve<T>();
                }

                if (_parentContainer != null)
                {
                    return _parentContainer.Resolve<T>();
                }
            }
            finally
            {
                _resolutionsCache.Remove(type);
            }

            throw new Exception($"DI: Couldn't find dependency for Type {type.FullName}");
        }

        public void RegisterFactory<T>(Func<IContainer, T> factory)
        {
            RegisterFactoryInternal(factory);
        }

        public void RegisterInstance<T>(T instance)
        {
            RegisterInstanceInternal(instance);
        }

        void RegisterFactoryInternal<T>(Func<IContainer, T> factory)
        {
            Type type = typeof(T);

            if (_entriesMap.ContainsKey(type))
            {
                throw new Exception($"DI: Factory for Type {type.FullName} has already registered");
            }

            var entry = new Entry<T>(this, factory);

            _entriesMap[type] = entry;
        }

        void RegisterInstanceInternal<T>(T instance)
        {
            Type type = typeof(T);

            if (_entriesMap.ContainsKey(type))
            {
                throw new Exception($"DI: Instance for Type {type.FullName} has already registered");
            }

            var entry = new Entry<T>(instance);

            _entriesMap[type] = entry;
        }
    }
}
