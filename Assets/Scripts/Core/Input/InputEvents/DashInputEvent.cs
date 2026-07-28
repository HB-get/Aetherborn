using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    /// <summary>
    /// Event for when user presses dash input
    /// </summary>
    public struct DashInputEvent : IEvent
    {
        public Object Source { get; }

        public DashInputEvent(Object source)
        {
            Source = source;
        }
    }
}