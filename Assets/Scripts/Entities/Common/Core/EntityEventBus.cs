using System;
using Aetherborn.Core.Events;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// An implementation of event bus used to communicate between entity components
    /// </summary>
    public class EntityEventBus : MonoBehaviour, IEventBus
    {
        private readonly IEventBus _bus = new EventBus();
        
        public void Publish<TEvent>(TEvent evt) where TEvent : struct
        {
            _bus.Publish(evt);
        }

        public void Subscribe<TEvent>(Object subscriber, Action<TEvent> handler) where TEvent : struct
        {
            _bus.Subscribe(subscriber, handler);
        }

        public void Unsubscribe<TEvent>(Action<TEvent> handler) where TEvent : struct
        {
            _bus.Unsubscribe(handler);
        }
    }
}