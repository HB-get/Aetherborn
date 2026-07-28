using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Event raised when an impulse is applied to a character
    /// </summary>
    public struct ImpulseAppliedEvent : IEvent
    {
        public Object Source { get; }

        public Impulse Impulse { get; }
        
        public ImpulseAppliedEvent(Object source, Impulse impulse)
        {
            Source = source;
            
            Impulse = impulse;
        }
    }
}