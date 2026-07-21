using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    public readonly struct InteractInputEvent : IEvent
    {
        public Object Source { get; }

        public InteractInputEvent(Object source)
        {
            Source = source;
        }
    }
}