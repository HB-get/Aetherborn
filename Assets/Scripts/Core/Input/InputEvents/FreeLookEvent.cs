using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    /// <summary>
    /// Event for when user presses free look input
    /// </summary>
    public struct FreeLookEvent : IEvent
    {
        public Object Source { get; }
        
        public bool IsFreeLook { get; }

        public FreeLookEvent(Object source, bool isFreeLook)
        {
            Source = source;
            
            IsFreeLook = isFreeLook;
        }
    }
}