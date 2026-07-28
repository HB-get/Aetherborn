using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    /// <summary>
    /// Event for when user presses jump input
    /// </summary>
    public struct JumpInputEvent : IEvent
    {
        public Object Source { get; }

        public JumpInputEvent(Object source)
        {
            Source = source;
        }
    }
}