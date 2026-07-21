using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public readonly struct ContactAppliedEvent
    {
        public readonly GameObject target;
        public readonly ContactHit hit;
        public readonly ContactEffect effect;
        public readonly GameObject source;
        
        public ContactAppliedEvent(GameObject target, ContactHit hit, ContactEffect effect, GameObject source)
        {
            this.target = target;
            this.hit = hit;
            this.effect = effect;
            this.source = source;
        }
    }
}