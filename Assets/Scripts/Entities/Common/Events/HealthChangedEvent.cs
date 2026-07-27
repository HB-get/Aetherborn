using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public struct HealthChangedEvent : IEvent
    {
        public Object Source { get; }
        
        public int HealthChange { get; }

        public HealthChangedEvent(Object source, int healthChange)
        {
            Source = source;
            
            HealthChange = healthChange;
        }
    }
}