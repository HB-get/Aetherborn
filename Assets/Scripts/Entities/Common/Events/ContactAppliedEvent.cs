using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public readonly struct ContactAppliedEvent : IEvent
    {
        public Object Source { get; }
        
        public readonly ContactHit hit;
        public readonly ContactEffect effect;
        
        public ContactAppliedEvent(Object source, ContactHit hit, ContactEffect effect)
        {
            Source = source;
            
            this.hit = hit;
            this.effect = effect;
        }
    }
}