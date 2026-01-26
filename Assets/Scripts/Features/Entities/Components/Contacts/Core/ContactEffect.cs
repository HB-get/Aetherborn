using UnityEngine;
using System.Collections.Generic;

namespace Aetherborn.Features.Entities
{
    [System.Serializable]
    public abstract class ContactEffect : ScriptableObject
    {
        public ContactType Type;
        public float ContactCooldown;
        public List<ContactSourceTypes> ValidTargets;

        public virtual bool CanApply(ContactSourceTypes other)
        {
            return ValidTargets != null && ValidTargets.Contains(other);
        }
        public abstract void Apply(GameObject gameObject, ContactHit hit);
    }
}