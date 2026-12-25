using System;
using System.Collections.Generic;

namespace Assets.MyLearnProject.Scripts.DI
{
    public class DIContainer
    {
        private readonly Dictionary<Type, object> _registeredServices = new();

        public void Register<T>(T instance)
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance), $"Type {typeof(T).Name} is null.");

            if (!_registeredServices.TryAdd(typeof(T), instance))
                throw new InvalidOperationException($"Type {typeof(T).Name} is already registered.");
        }

        public T Resolve<T>()
        {
            if (_registeredServices.TryGetValue(typeof(T), out object instance))
                return (T)instance;

            throw new InvalidOperationException($"Type {typeof(T).Name} is not registered.");
        }
    }
}
