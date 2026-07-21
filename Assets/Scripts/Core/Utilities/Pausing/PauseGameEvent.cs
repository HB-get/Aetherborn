using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Utilities
{
    public readonly struct PauseGameEvent : IEvent
    {
        public Object Source { get; }
        
        public readonly bool isPaused;
        
        public PauseGameEvent(Object source, bool isPaused)
        {
            Source = source;
            
            this.isPaused = isPaused;
        }
    }
}