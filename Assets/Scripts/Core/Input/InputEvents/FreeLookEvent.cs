using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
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