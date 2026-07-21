using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public readonly struct DeathEvent : IEvent
    {
        public Object Source { get; }
        
        public DeathEvent(Object source)
        {
            Source = source;
        }
        
    }
}