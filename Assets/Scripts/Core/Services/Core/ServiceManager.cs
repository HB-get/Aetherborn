using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Aetherborn.Core.Services
{
    /// <summary>
    /// Static game object responsible for managing shared services
    /// </summary>
    public sealed class ServiceManager : MonoBehaviour
    {
        private ServiceLocator _services;
        private List<IUpdatableService> _updatables = new();
        private List<IFixedUpdatableService> _fixedUpdatables = new();

        private static ServiceManager _instance;

        public static bool IsReady => _instance != null;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            _services = new ServiceLocator();
        }

        private void Update()
        {
            foreach (IUpdatableService u in _updatables)
            {
                u.Tick();
            }
        }

        private void FixedUpdate()
        {
            foreach (IFixedUpdatableService f in _fixedUpdatables)
            {
                f.FixedTick();
            }
        }

        private void OnDestroy()
        {
            if (_instance != this)
            {
                return;
            }

            foreach (IService service in _services.GetAll())
            {
                _services.Unregister(service);
            }

            _instance = null;
            Destroy(this);
        }

        /// <summary>
        /// Return a service from the Locator
        /// </summary>
        public static T GetService<T>() where T : class 
            => !_instance ? null : _instance._services?.Get<T>();

        /// <summary>
        /// Register a service with the locator
        /// </summary>
        public static void RegisterService<T>(IService service) where T : class
        {
            if (!_instance)
            {
                return;
            }
            
            _instance._services?.Register<T>(service);
        }

        /// <summary>
        /// Prevent any additional services being registered
        /// And initialize services
        /// </summary>
        public static IEnumerator CompleteRegistration()
        {
            if (!_instance)
            {
                throw new NullReferenceException("ServiceManager instance has not been set.");
            }

            _instance._services.CompleteRegistration();

            // Async initialize
            foreach (IAsyncInitialisableService service in 
                     _instance._services.GetAll().OfType<IAsyncInitialisableService>().ToList())
            {
                yield return service.AsyncInitialise();
            }

            // Register updatables list for later update
            _instance._updatables = _instance._services.GetAll().OfType<IUpdatableService>().ToList();
            _instance._fixedUpdatables = _instance._services.GetAll().OfType<IFixedUpdatableService>().ToList();
        }
    }
}
