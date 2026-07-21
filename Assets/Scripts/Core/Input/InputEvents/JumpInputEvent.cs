using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    public readonly struct JumpInputEvent : IEvent
    {
        public Object Source { get; }

        public JumpInputEvent(Object source)
        {
            Source = source;
        }
    }
}