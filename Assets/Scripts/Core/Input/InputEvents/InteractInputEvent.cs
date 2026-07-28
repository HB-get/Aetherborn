using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    /// <summary>
    /// Event for when user presses interact input
    /// </summary>
    public struct InteractInputEvent : IEvent
    {
        public Object Source { get; }

        public InteractInputEvent(Object source)
        {
            Source = source;
        }
    }
}