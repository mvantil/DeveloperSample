using System;
using System.Collections.Generic;

namespace DeveloperSample.Container
{
    public class Container
    {

        private readonly Dictionary<Type, Type> _bindings = new();

        public void Bind(Type interfaceType, Type implementationType)
        {
            if (!interfaceType.IsInterface)
                throw new ArgumentException("interfaceType must be an interface");

            if (!interfaceType.IsAssignableFrom(implementationType))
                throw new ArgumentException("implementationType must implement the interface");

            _bindings[interfaceType] = implementationType;
        }

        public T Get<T>()
        {
            var type = typeof(T);

            if (!_bindings.ContainsKey(type))
                throw new InvalidOperationException($"Type {type.Name} is not registered");

            var implementationType = _bindings[type];

            return (T)Activator.CreateInstance(implementationType)!;
        }
    }
}