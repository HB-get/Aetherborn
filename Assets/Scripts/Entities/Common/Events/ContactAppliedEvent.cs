using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public struct ContactAppliedEvent : IEvent
    {
        public Object Source { get; }
        
        public ContactHit Hit { get; }
        public ContactEffect Effect { get; }
        
        public ContactAppliedEvent(Object source, ContactHit hit, ContactEffect effect)
        {
            Source = source;
            
            Hit = hit;
            Effect = effect;
        }
    }
}