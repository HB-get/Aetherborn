using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    public struct ZoomEvent : IEvent
    {
        public Object Source { get; }

        public readonly float zoomAmount;
        
        public ZoomEvent(Object source, float zoomAmount)
        {
            Source = source;
            
            this.zoomAmount = zoomAmount;
        }
    }
}