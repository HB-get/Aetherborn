using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    public readonly struct LookEvent : IEvent
    {
        public Object Source { get; }

        public readonly Vector2 lookDirection;

        public LookEvent(Object source, Vector2 lookDirection)
        {
            Source = source;

            this.lookDirection = lookDirection;
        }
    }
}