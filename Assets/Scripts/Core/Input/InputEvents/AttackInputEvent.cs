using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    /// <summary>
    /// Event for when user presses attack input
    /// </summary>
    public struct AttackInputEvent : IEvent
    {
        public Object Source { get; }

        public AttackInputEvent(Object source)
        {
            Source = source;
        }
    }
}