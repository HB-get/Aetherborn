using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    public readonly struct DashInputEvent : IEvent
    {
        public Object Source { get; }

        public DashInputEvent(Object source)
        {
            Source = source;
        }
    }
}