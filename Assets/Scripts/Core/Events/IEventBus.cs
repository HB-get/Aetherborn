using System;

namespace Aetherborn.Core.Events
{
    /// <summary>
    /// A typed event bus that supports publish/subscribe with automatic
    /// unsubscription when the subscriber is destroyed
    /// </summary>
    public interface IEventBus
    {
        /// <summary>Publish an event to all current subscribers</summary>
        void Publish<TEvent>(TEvent evt) where TEvent : struct;

        /// <summary>
        /// Subscribe to an event type
        /// </summary>
        void Subscribe<TEvent>(UnityEngine.Object subscriber, Action<TEvent> handler)
            where TEvent : struct;

        /// <summary>
        /// Unsubscribe from an event type.
        /// </summary>
        void Unsubscribe<TEvent>(Action<TEvent> handler) where TEvent : struct;
    }
}