using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    /// <summary>
    /// Event for when user moves mouse to look
    /// </summary>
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