using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Core.Events
{
    public class EventBus : MonoBehaviour, IEventBus
    {
        private readonly Dictionary<Type, List<Subscription>> _subscriptions = new();

        private sealed class Subscription
        {
            public UnityEngine.Object subscriber;
            public Delegate handler;
            public bool IsAlive => subscriber;  
        }
        
        public void Publish<TEvent>(TEvent e) where TEvent : struct
        {
            List<Subscription> handlers;
            lock (_subscriptions)
            {
                if (!_subscriptions.TryGetValue(typeof(TEvent), out handlers))
                {
                    return; // no subscribers
                }
            }

            // Copy to array to allow handlers to unsubscribe during invoke
            Subscription[] snapshot;
            lock (handlers)
            {
                snapshot = handlers.ToArray();
            }

            foreach (Subscription sub in snapshot)
            {
                if (sub.IsAlive && sub.handler is Action<TEvent> typedHandler)
                {
                    typedHandler(e);
                }
            }

            CleanupDeadSubscriptions(handlers);
        }

        public void Subscribe<TEvent>(UnityEngine.Object subscriber, Action<TEvent> handler)
            where TEvent : struct
        {
            if (!subscriber)
            {
                throw new ArgumentNullException(nameof(subscriber));
            }
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            lock (_subscriptions)
            {
                if (!_subscriptions.TryGetValue(typeof(TEvent), out List<Subscription> handlers))
                {
                    handlers = new List<Subscription>();
                    _subscriptions[typeof(TEvent)] = handlers;
                }

                // Check for duplicate
                foreach (Subscription sub in handlers)
                {
                    if (sub.subscriber == subscriber && ReferenceEquals(sub.handler, handler))
                    {
                        return; // already subscribed
                    }
                }

                handlers.Add(new Subscription { subscriber = subscriber, handler = handler });
            }
        }

        public void Unsubscribe<TEvent>(Action<TEvent> handler) where TEvent : struct
        {
            lock (_subscriptions)
            {
                if (!_subscriptions.TryGetValue(typeof(TEvent), out List<Subscription> handlers))
                {
                    return;
                }

                handlers.RemoveAll(sub => ReferenceEquals(sub.handler, handler));
            }
        }

        private void CleanupDeadSubscriptions(List<Subscription> handlers)
        {
            handlers.RemoveAll(sub => !sub.IsAlive);
        }
    }
}