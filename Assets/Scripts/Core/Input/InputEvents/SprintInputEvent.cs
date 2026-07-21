using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    public readonly struct SprintInputEvent : IEvent
    {
        public Object Source { get; }
        
        public readonly bool isSprinting;

        public SprintInputEvent(Object source, bool isSprinting)
        {
            Source = source;
            
            this.isSprinting = isSprinting;
        }
    }
}