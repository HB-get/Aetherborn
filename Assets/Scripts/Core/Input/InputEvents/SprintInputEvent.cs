using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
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