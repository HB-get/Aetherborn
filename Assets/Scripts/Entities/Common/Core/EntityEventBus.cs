using System;
using Aetherborn.Core.Events;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Aetherborn.Entities.Common
{
    public class EntityEventBus : MonoBehaviour, IEventBus
    {
        public IEventBus Bus { get; } = new EventBus();
        
        public void Publish<TEvent>(TEvent evt) where TEvent : struct
        {
            Bus.Publish(evt);
        }

        public void Subscribe<TEvent>(Object subscriber, Action<TEvent> handler) where TEvent : struct
        {
            Bus.Subscribe(subscriber, handler);
        }

        public void Unsubscribe<TEvent>(Action<TEvent> handler) where TEvent : struct
        {
            Bus.Unsubscribe(handler);
        }
    }
}