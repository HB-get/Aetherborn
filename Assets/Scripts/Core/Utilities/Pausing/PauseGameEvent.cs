using UnityEngine;

namespace Aetherborn.Core.Utilities
{
    public readonly struct PauseGameEvent
    {
        public readonly bool isPaused;
        
        public PauseGameEvent(bool isPaused)
        {
            this.isPaused = isPaused;
        }
    }
}