using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public readonly struct ImpulseAppliedEvent
    {
        public readonly GameObject source;
        public readonly GameObject target;

        public readonly Impulse impulse;
        
        public ImpulseAppliedEvent(GameObject source, GameObject target, Impulse impulse)
        {
            this.source = source;
            this.target = target;
            this.impulse = impulse;
        }
    }
}