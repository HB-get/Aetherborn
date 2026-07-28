using System;

namespace Aetherborn.Core.Events
{
    /// <summary>
    /// Interface used for EventBuses
    /// </summary>
    public interface IEventBus
    {
        /// <summary>
        /// Publish an event to all current subscribers
        /// </summary>
        void Publish<TEvent>(TEvent evt) where TEvent : IEvent;

        /// <summary>
        /// Subscribe to an event type
        /// </summary>
        void Subscribe<TEvent>(UnityEngine.Object subscriber, Action<TEvent> handler)
            where TEvent : IEvent;

        /// <summary>
        /// Unsubscribe from an event type.
        /// </summary>
        void Unsubscribe<TEvent>(Action<TEvent> handler) where TEvent : IEvent;
    }
}