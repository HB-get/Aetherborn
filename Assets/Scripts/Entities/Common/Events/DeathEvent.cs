using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Event raised when something dies
    /// </summary>
    public struct DeathEvent : IEvent
    {
        public Object Source { get; }
        
        public DeathEvent(Object source)
        {
            Source = source;
        }
        
    }
}