using System;
using System.Collections.Generic;

namespace BlendIn.Core
{
    /// <summary>
    /// Instance-scoped, typed service locator. The single <see cref="GameBootstrap"/>
    /// creates and owns one registry; everything else receives it explicitly.
    /// This is deliberately NOT a static singleton — game state never lives in
    /// static fields (spec section 40).
    /// </summary>
    public sealed class ServiceRegistry
    {
        private readonly Dictionary<Type, IService> _services = new Dictionary<Type, IService>();

        /// <summary>Registers a service under its implementation type and all its interfaces.</summary>
        /// <exception cref="InvalidOperationException">A service of the same type is already registered.</exception>
        public void Register(IService service)
        {
            if (service == null) throw new ArgumentNullException(nameof(service));
            Type implementationType = service.GetType();
            if (_services.ContainsKey(implementationType))
                throw new InvalidOperationException($"Service already registered: {implementationType.Name}");

            _services[implementationType] = service;
            foreach (Type contract in implementationType.GetInterfaces())
            {
                if (contract != typeof(IService))
                    _services[contract] = service;
            }
        }

        /// <summary>Resolves a registered service by contract or implementation type.</summary>
        /// <exception cref="InvalidOperationException">Nothing is registered under <typeparamref name="T"/>.</exception>
        public T Get<T>() where T : class, IService
        {
            if (_services.TryGetValue(typeof(T), out IService service))
                return (T)service;
            throw new InvalidOperationException(
                $"Service not registered: {typeof(T).Name}. Check GameBootstrap registration order.");
        }

        /// <summary>True when a service is registered under <typeparamref name="T"/>.</summary>
        public bool Has<T>() where T : class, IService => _services.ContainsKey(typeof(T));

        /// <summary>All registered services in registration order (used for init and shutdown).</summary>
        public IEnumerable<IService> All => _services.Values;

        /// <summary>Removes every service. Used only on shutdown.</summary>
        public void Clear() => _services.Clear();
    }
}
