using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Aetherborn.Core.Services 
{
    /// <summary>
    /// Implementation of a class that stores retrievable references to singleton services
    /// </summary>
    public sealed class ServiceLocator
    {
        private readonly Dictionary<Type, IService> _services = new();
        private readonly object _lock = new();
        private bool _registrationPhaseCompleted = false;

        /// <summary>
        /// Registers a singleton service
        /// </summary>
        public void Register<TService>(IService service)
            where TService : class
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            lock (_lock)
            {
                if (_registrationPhaseCompleted)
                {
                    throw new InvalidOperationException($"Cannot register {typeof(TService).Name} after registration phase is complete.");
                }

                if (_services.ContainsKey(typeof(TService)))
                {
                    throw new InvalidOperationException($"Service {typeof(TService).Name} is already registered.");
                }

                _services[typeof(TService)] = service;
            }
        }

        /// <summary>
        /// Remove a registered service
        /// </summary>
        public void Unregister(IService service)
        {
            lock (_lock)
            {
                System.Type t = service.GetType();
                if (_services.ContainsKey(t))
                {
                    _services.Remove(t);
                }
            }
        }

        /// <summary>
        /// Retrieves a service instance.
        /// </summary>
        public TService Get<TService>() where TService : class
        {
            if (!_registrationPhaseCompleted)
            {
                throw new InvalidOperationException($"Cannot retrieve {typeof(TService).Name}: Registration phase not completed");
            }

            if (_services.TryGetValue(typeof(TService), out var service))
            {
                return (TService)service;
            }

            var allRegisteredServices = string.Join(", ", _services.Keys.Select(t => t.Name));
            var errorMessage = $"Service of type {typeof(TService).Name} has not been registered. " +
                              $"Available services: [{allRegisteredServices}]";

            throw new InvalidOperationException(errorMessage);
        }

        /// <summary>
        /// Checks if a given service type has been registered
        /// </summary>
        public bool Contains<TService>()
        {
            return _services.ContainsKey(typeof(TService));
        }

        /// <summary>
        /// Retrieves a collection of all registered services
        /// </summary>
        public IReadOnlyCollection<IService> GetAllTypes()
        {
            return new ReadOnlyCollection<IService>(_services.Values.ToList());
        }

        /// <summary>
        /// Retrieves a collection of all registered services
        /// </summary>
        public IReadOnlyCollection<IService> GetAll()
        {
            return new ReadOnlyCollection<IService>(_services.Values.ToList());
        }

        /// <summary>
        /// Disallow any future service registrations
        /// </summary>
        public void CompleteRegistration()
        {
            _registrationPhaseCompleted = true;
        }
    }
}
