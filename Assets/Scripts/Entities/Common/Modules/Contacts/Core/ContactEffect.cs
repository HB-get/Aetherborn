using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Aetherborn.Entities.Common
{
    [System.Serializable]
    public abstract class ContactEffect : ScriptableObject
    {
        public ContactType type;
        public float contactCooldown;
        public List<ContactSourceTypes> validTargets;

        public virtual bool CanApply(List<ContactSourceTypes> other)
        {
            return validTargets != null && validTargets.Any(other.Contains);
        }
        public abstract void Apply(GameObject gameObject, ContactHit hit);
    }
}