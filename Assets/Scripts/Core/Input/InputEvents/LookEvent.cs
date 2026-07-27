using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    public struct LookEvent : IEvent
    {
        public Object Source { get; }

        public Vector2 LookDirection { get; }

        public LookEvent(Object source, Vector2 lookDirection)
        {
            Source = source;

            LookDirection = lookDirection;
        }
    }
}