using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    public struct MoveInputEvent : IEvent
    {
        public Object Source { get; }
        
        public Vector2 moveInput;
        
        public MoveInputEvent(Object source, Vector2 moveInput)
        {
            Source = source;
            
            this.moveInput = moveInput;
        }
    }
}