using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    public struct DashInputEvent : IEvent
    {
        public Object Source { get; }

        public DashInputEvent(Object source)
        {
            Source = source;
        }
    }
}