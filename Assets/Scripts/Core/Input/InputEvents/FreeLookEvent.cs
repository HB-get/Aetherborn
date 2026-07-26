using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    public struct FreeLookEvent : IEvent
    {
        public Object Source { get; }
        
        public readonly bool isFreeLook;

        public FreeLookEvent(Object source, bool isFreeLook)
        {
            Source = source;
            
            this.isFreeLook = isFreeLook;
        }
    }
}