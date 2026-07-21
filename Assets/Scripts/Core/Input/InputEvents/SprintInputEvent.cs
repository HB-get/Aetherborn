using UnityEngine;

namespace Aetherborn.Core.Input
{
    public readonly struct SprintInputEvent
    {
        public readonly bool isSprinting;
        
        public SprintInputEvent(bool isSprinting)
        {
            this.isSprinting = isSprinting;
        }
    }
}