using UnityEngine;

namespace Aetherborn.Features.Entities
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>
    /// Executes the effects of contacts for this frame
    /// </summary>
    public class ContactResolver : MonoBehaviour
    {
        public List<ContactSourceTypes> ContactSource;

        /// <summary>
        /// What this object does to others when they contact
        /// </summary>
        public List<ContactEffect> ContactEffects;

        private HashSet<Collider> _touchingThisFrame = new();
        private HashSet<Collider> _wasTouching = new();

        // Attack deduplication
        private Queue<(ContactResolver, int)> _consumedAttackIds = new();
        private const int MAX_ATTACK_IDS = 256;

        /// <summary>
        /// Reset for the frame and then iterate through contacts in the context and raise contacts for each
        /// </summary>
        public void ProcessContacts(IContactsContext context)
        {
            // Swap contact sets to derive enter/stay information
            var temp = _wasTouching;
            _wasTouching = _touchingThisFrame;
            _touchingThisFrame = temp;
            _touchingThisFrame.Clear();

            // Process all contacts detected this frame
            foreach (ContactHit hit in context.ContactHits)
            {
                if (hit.Col != null)
                {
                    _touchingThisFrame.Add(hit.Col);
                }

                RaiseContact(hit);
            }
        }
        
        /// <summary>
        /// Attempt to apply contact effects for this and/or the contacted object
        /// depending on the contact type
        /// </summary>
        private void RaiseContact(ContactHit hit)
        {
            if (hit.Col == null || !hit.Col.TryGetComponent<ContactResolver>(out var other))
            {
                return;
            }

            switch (hit.Type)
            {
                case ContactType.SweepContact:
                    ApplyEffects(hit, other.ContactEffects);
                    other.ApplyEffects(hit, ContactEffects);
                    break;
                case ContactType.VolumeEvent when !_wasTouching.Contains(hit.Col):
                    ApplyEffects(hit, other.ContactEffects);
                    break;
                case ContactType.AttackEvent:
                    if (other.GetIsAttackNew(hit, this))
                    {
                        other.ApplyEffects(hit, hit.Attack.Effects);
                    }
                    break;
                
            }
        }

        /// <summary>
        /// Return true if the contact is an attack that has not yet hit this object
        /// </summary>
        public bool GetIsAttackNew(ContactHit hit, ContactResolver other)
        {
            if (hit.Attack != null)
            {
                if (_consumedAttackIds.Contains((other, hit.Attack.InstanceId)))
                {
                    return false;
                }

                _consumedAttackIds.Enqueue((other, hit.Attack.InstanceId));
                if (_consumedAttackIds.Count > MAX_ATTACK_IDS)
                {
                    _consumedAttackIds.Dequeue();
                }

                return true;
            }

            return false;
        }

        /// <summary>
        /// Execute the supplied list of contact effects on this object
        /// </summary>
        public void ApplyEffects(ContactHit hit, List<ContactEffect> effects)
        {
            foreach (ContactEffect effect in effects)
            {
                if (!effect.CanApply(ContactSource))
                {
                    continue;
                }

                effect.Apply(gameObject, hit);
            }
        }
    }

}