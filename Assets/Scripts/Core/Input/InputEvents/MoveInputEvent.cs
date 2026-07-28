using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    /// <summary>
    /// Event for when user presses move input
    /// </summary>
    public struct MoveInputEvent : IEvent
    {
        public Object Source { get; }
        
        public Vector2 MoveInput { get; }
        
        public MoveInputEvent(Object source, Vector2 moveInput)
        {
            Source = source;
            
            MoveInput = moveInput;
        }
    }
}