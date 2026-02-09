using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Aetherborn.Features.Entities
{
    [System.Serializable]
    public abstract class ContactEffect : ScriptableObject
    {
        public ContactType Type;
        public float ContactCooldown;
        public List<ContactSourceTypes> ValidTargets;

        public virtual bool CanApply(List<ContactSourceTypes> other)
        {
            return ValidTargets != null && ValidTargets.Any(a => other.Contains(a));
        }
        public abstract void Apply(GameObject gameObject, ContactHit hit);
    }
}