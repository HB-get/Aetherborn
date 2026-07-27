using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Aetherborn.Entities.Common
{
    [System.Serializable]
    public abstract class ContactEffect : ScriptableObject
    {
        private static int _nextId;
        public int InstanceId { get; }

        protected ContactEffect()
        {
            InstanceId = _nextId++;
        }
        
        [field: SerializeField] public float ContactCooldown {get; private set;}
        
        [field: SerializeField] public ContactType Type {get; private set;}
        [field: SerializeField] public List<ContactSourceTypes> ValidTargets {get; private set;}

        public virtual bool CanApply(List<ContactSourceTypes> other)
        {
            return ValidTargets != null && ValidTargets.Any(other.Contains);
        }
        
        public abstract void Apply(GameObject gameObject, ContactHit hit);
    }
}