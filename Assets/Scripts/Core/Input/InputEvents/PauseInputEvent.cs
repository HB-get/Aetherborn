using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    /// <summary>
    /// Event for when user presses pause input
    /// </summary>
    public struct PauseInputEvent : IEvent
    {
        public Object Source { get; }
        
        public PauseInputEvent(Object source)
        {
            Source = source;
        }
    }
}