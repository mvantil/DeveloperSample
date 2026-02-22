using System;
using System.Collections.Generic;

namespace DeveloperSample.Container
{
    public class Container
    {
        private readonly Dictionary<Type, Type> _bindings = new();

        public void Bind(Type interfaceType, Type implementationType)
        {
            if (interfaceType?.IsInterface != true)
                throw new ArgumentException("Invalid interface type");

            if (implementationType?.IsClass != true)
                throw new ArgumentException("Invalid implementation type");

            if (!interfaceType.IsAssignableFrom(implementationType))
                throw new ArgumentException("Implementation must implement the interface");

            _bindings.Add(interfaceType, implementationType);
        }

        public T Get<T>() where T : class
        {
            var interfaceType = typeof(T);
            if (!_bindings.TryGetValue(interfaceType, out var implementationType))
                throw new InvalidOperationException("Binding not found");

            var instance = Activator.CreateInstance(implementationType);
            return (T)instance;
        }
    }
}