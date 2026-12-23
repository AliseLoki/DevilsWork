using System;
using System.Collections.Generic;

namespace Assets.MyLearnProject.Scripts.DI
{
    public class DIContainer
    {
        private readonly Dictionary<Type, object> _registeredObjects = new();

        public void Register<T>(T instance)
        {
            if (_registeredObjects.ContainsKey(typeof(T)))
            {
                throw new InvalidOperationException($"Type {typeof(T).Name} is already registered.");
            }

            _registeredObjects.Add(typeof(T), instance);
        }

        public T Resolve<T>()
        {
            if (_registeredObjects.TryGetValue(typeof(T), out object instance))
            {
                return (T) instance;
            }
            else
            {
              throw new  InvalidOperationException($"Type {typeof(T).Name} is not registered.");
            }
        }
    }
}
