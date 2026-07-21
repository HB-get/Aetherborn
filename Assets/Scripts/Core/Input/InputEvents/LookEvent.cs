using UnityEngine;

namespace Aetherborn.Core.Input
{
    public readonly struct LookEvent
    {
        public readonly Vector2 lookDirection;
        
        public LookEvent(Vector2 lookDirection)
        {
            this.lookDirection = lookDirection;
        }
    }
}