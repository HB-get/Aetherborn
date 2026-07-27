using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Utilities
{
    public struct PauseGameEvent : IEvent
    {
        public Object Source { get; }
        
        public bool IsPaused { get; }
        
        public PauseGameEvent(Object source, bool isPaused)
        {
            Source = source;
            
            IsPaused = isPaused;
        }
    }
}