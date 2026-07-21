using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public readonly struct ImpulseAppliedEvent : IEvent
    {
        public Object Source { get; }

        public readonly Impulse impulse;
        
        public ImpulseAppliedEvent(Object source, Impulse impulse)
        {
            Source = source;
            
            this.impulse = impulse;
        }
    }
}