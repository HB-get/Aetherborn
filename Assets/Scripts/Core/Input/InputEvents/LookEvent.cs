using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    public struct LookEvent : IEvent
    {
        public Object Source { get; }

        public Vector2 lookDirection;

        public LookEvent(Object source, Vector2 lookDirection)
        {
            Source = source;

            this.lookDirection = lookDirection;
        }
    }
}