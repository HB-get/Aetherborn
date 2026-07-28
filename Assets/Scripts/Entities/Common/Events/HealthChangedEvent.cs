using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Event raised when something has its health changed
    /// </summary>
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