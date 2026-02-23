using System;
using System.Collections.Generic;

namespace DeveloperSample.Container
{
    public class Container
    {
        private readonly Dictionary<Type, Type> _bindings = new Dictionary<Type, Type>();

        public void Bind(Type interfaceType, Type implementationType)
        {
            // Check if the interfaceType is assignable from the implementationType
            if (!interfaceType.IsAssignableFrom(implementationType))
            {
                throw new ArgumentException($"{implementationType} does not implement {interfaceType}");
            }

            _bindings[interfaceType] = implementationType;
        }

        public T Get<T>()
        {
            Type requestedType = typeof(T);

            if (_bindings.ContainsKey(requestedType))
            {
                Type implementationType = _bindings[requestedType];

                // Return the instance by using Activator to create an instance of the implementation type
                return (T)Activator.CreateInstance(implementationType);
            }

            throw new InvalidOperationException($"No binding found for {requestedType}");
        }
    }
}