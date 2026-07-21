using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public readonly struct HealthChangedEvent : IEvent
    {
        public Object Source { get; }
        
        public readonly int healthChange;

        public HealthChangedEvent(Object source, int healthChange)
        {
            Source = source;
            
            this.healthChange = healthChange;
        }
    }
}