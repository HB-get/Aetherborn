using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Input
{
    public struct AttackInputEvent : IEvent
    {
        public Object Source { get; }

        public AttackInputEvent(Object source)
        {
            Source = source;
        }
    }
}