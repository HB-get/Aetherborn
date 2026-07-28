using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    /// <summary>
    /// Event for when user scrolls mouse wheel to zoom
    /// </summary>
    public struct ZoomEvent : IEvent
    {
        public Object Source { get; }

        public float ZoomAmount { get; }
        
        public ZoomEvent(Object source, float zoomAmount)
        {
            Source = source;
            
            ZoomAmount = zoomAmount;
        }
    }
}