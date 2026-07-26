using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public struct ContactAppliedEvent : IEvent
    {
        public Object Source { get; }
        
        public ContactHit hit;
        public ContactEffect effect;
        
        public ContactAppliedEvent(Object source, ContactHit hit, ContactEffect effect)
        {
            Source = source;
            
            this.hit = hit;
            this.effect = effect;
        }
    }
}