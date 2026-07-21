using UnityEngine;

namespace Aetherborn.Core.Input
{
    public readonly struct ZoomEvent
    {
        public readonly float zoomAmount;
        
        public ZoomEvent(float zoomAmount)
        {
            this.zoomAmount = zoomAmount;
        }
    }
}