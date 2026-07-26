using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public struct ImpulseAppliedEvent : IEvent
    {
        public Object Source { get; }

        public Impulse impulse;
        
        public ImpulseAppliedEvent(Object source, Impulse impulse)
        {
            Source = source;
            
            this.impulse = impulse;
        }
    }
}