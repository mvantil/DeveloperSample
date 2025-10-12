using System;
using System.Collections.Generic;

namespace DeveloperSample.Container
{
    public class Container
    {
        private readonly Dictionary<Type, Type> _bindings = new Dictionary<Type, Type>();

        public void Bind(Type interfaceType, Type implementationType)
        {
            if (interfaceType == null)
            {
                throw new ArgumentNullException(nameof(interfaceType));
            }
            if (implementationType == null)
            {
                throw new ArgumentNullException(nameof(implementationType));
            }
            if (!interfaceType.IsAssignableFrom(implementationType))
            {
                throw new ArgumentException($"Type '{implementationType.Name}' does not implement interface '{interfaceType.Name}'");
            }
            _bindings[interfaceType] = implementationType;
        }
        public T Get<T>()
        {
            Type interfaceType = typeof(T);

            if (!_bindings.TryGetValue(interfaceType, out Type implementationType))
            {
                throw new InvalidOperationException($"No binding found for type '{interfaceType.Name}'");
            }

            return (T)Activator.CreateInstance(implementationType);
        }

    }
}