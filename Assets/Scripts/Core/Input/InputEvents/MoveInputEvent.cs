using UnityEngine;

namespace Aetherborn.Core.Input
{
    public readonly struct MoveInputEvent
    {
        public readonly Vector2 moveInput;
        
        public MoveInputEvent(Vector2 moveInput)
        {
            this.moveInput = moveInput;
        }
    }
}