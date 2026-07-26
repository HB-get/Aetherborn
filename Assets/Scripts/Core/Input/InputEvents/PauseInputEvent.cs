using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    public struct PauseInputEvent : IEvent
    {
        public Object Source { get; }
        
        public PauseInputEvent(Object source)
        {
            Source = source;
        }
    }
}