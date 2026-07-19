using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Executes the effects of contacts for this frame
    /// </summary>
    public class ContactResolver : MonoBehaviour
    {
        public List<ContactSourceTypes> contactSource;

        /// <summary>
        /// What this object does to others when they contact
        /// </summary>
        public List<ContactEffect> contactEffects;

        private readonly HashSet<Collider> _touchingThisFrame = new();
        private HashSet<Collider> _wasTouching = new();

        // Attack deduplication
        private readonly Queue<(ContactResolver, int)> _consumedAttackIds = new();
        private const int MaxAttackIds = 256;

        /// <summary>
        /// Reset for the frame and then iterate through contacts in the context and raise contacts for each
        /// </summary>
        public void ProcessContacts(IContactsContext context)
        {
            _wasTouching = _touchingThisFrame;
            _touchingThisFrame.Clear();

            // Process all contacts detected this frame
            foreach (ContactHit hit in context.ContactHits)
            {
                if (hit.col)
                {
                    _touchingThisFrame.Add(hit.col);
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
            if (!hit.col || !hit.col.TryGetComponent(out ContactResolver other))
            {
                return;
            }

            switch (hit.type)
            {
                case ContactType.SweepContact:
                    ApplyEffects(hit, other.contactEffects);
                    other.ApplyEffects(hit, contactEffects);
                    break;
                case ContactType.VolumeEvent when !_wasTouching.Contains(hit.col):
                    ApplyEffects(hit, other.contactEffects);
                    break;
                case ContactType.AttackEvent:
                    if (other.GetIsAttackNew(hit, this))
                    {
                        other.ApplyEffects(hit, hit.attack.Effects);
                    }
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        /// Return true if the contact is an attack that has not yet hit this object
        /// </summary>
        private bool GetIsAttackNew(ContactHit hit, ContactResolver other)
        {
            if (hit.attack == null)
            {
                return false;
            }

            if (_consumedAttackIds.Contains((other, hit.attack.InstanceId)))
            {
                return false;
            }

            _consumedAttackIds.Enqueue((other, hit.attack.InstanceId));
            if (_consumedAttackIds.Count > MaxAttackIds)
            {
                _consumedAttackIds.Dequeue();
            }

            return true;

        }

        /// <summary>
        /// Execute the supplied list of contact effects on this object
        /// </summary>
        private void ApplyEffects(ContactHit hit, List<ContactEffect> effects)
        {
            foreach (ContactEffect effect in effects)
            {
                if (!effect.CanApply(contactSource))
                {
                    continue;
                }

                effect.Apply(gameObject, hit);
            }
        }
    }

}