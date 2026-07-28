using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    /// <summary>
    /// Event for when user presses sprint input
    /// </summary>
    public struct SprintInputEvent : IEvent
    {
        public Object Source { get; }
        
        public bool IsSprinting { get; }

        public SprintInputEvent(Object source, bool isSprinting)
        {
            Source = source;
            
            IsSprinting = isSprinting;
        }
    }
}