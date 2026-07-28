using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Executes the effects of contacts for this frame
    /// </summary>
    public class ContactResolver : MonoBehaviour, IContactResolver
    {
        [field: SerializeField] public List<ContactSourceTypes> ContactSources { get; private set; }
        [field: SerializeField] public List<ContactEffect> ContactEffects { get;  private set; }

        private readonly ContactCooldownManager _cooldownManager = new();

        public void ProcessContacts(CharacterContext ctx)
        {
            float currentTime = Time.time;

            foreach (ContactHit hit in ctx.Frame.ContactHits)
            {
                RaiseContact(hit, currentTime);
            }

            _cooldownManager.Update(currentTime);
        }

        private void RaiseContact(ContactHit hit, float currentTime)
        {
            if (!hit.Col || !hit.Col.TryGetComponent(out ContactResolver other))
            {
                return;
            }

            switch (hit.Type)
            {
                case ContactType.SweepContact:
                    HandleSweepContact(hit, other, currentTime);
                    break;
                case ContactType.VolumeEvent:
                    HandleVolumeContact(hit, other, currentTime);
                    break;
                case ContactType.AttackEvent:
                    HandleAttackContact(hit, other, currentTime);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void HandleSweepContact(ContactHit hit, ContactResolver other, float currentTime)
        {
            // Other's effects -> me
            ApplyEffects(hit, other.ContactEffects, ContactType.SweepContact, other.GetInstanceID(), currentTime);

            // My effects -> other
            other.ApplyEffects(hit, ContactEffects, ContactType.SweepContact, GetInstanceID(), currentTime);
        }

        private void HandleVolumeContact(ContactHit hit, ContactResolver other, float currentTime)
        {
            // Volume (other) -> this object
            ApplyEffects(hit, other.ContactEffects, ContactType.VolumeEvent, other.GetInstanceID(), currentTime);
        }

        private void HandleAttackContact(ContactHit hit, ContactResolver other, float currentTime)
        {
            if (hit.Attack == null)
            {
                return;
            }

            int targetId = other.GetInstanceID();
            int sourceId = GetInstanceID();
            int effectId = hit.Attack.InstanceId;
            float cooldown = hit.Attack.Duration;

            if (_cooldownManager.IsOnCooldown(targetId, sourceId, ContactType.AttackEvent, effectId, currentTime))
            {
                return;
            }

            _cooldownManager.ApplyCooldown(targetId, sourceId, ContactType.AttackEvent, cooldown, effectId, currentTime);

            foreach (ContactEffect effect in hit.Attack.Effects)
            {
                if (!effect.CanApply(other.ContactSources) || effect.Type != ContactType.AttackEvent)
                {
                    continue;
                }

                effect.Apply(other.gameObject, hit);
            }
        }

        private void ApplyEffects(ContactHit hit, List<ContactEffect> effects,
            ContactType type, int sourceId, float currentTime)
        {
            int targetId = GetInstanceID();
            foreach (ContactEffect effect in effects)
            {
                if (!effect)
                {
                    Debug.LogError($"{name}: received null effect");
                    continue;
                }
                
                if (!effect.CanApply(ContactSources) || type != effect.Type)
                {   
                    continue;
                }
                
                int effectId = effect.InstanceId;
                float cooldown = effect.ContactCooldown;
                
                if (_cooldownManager.IsOnCooldown(targetId, sourceId, type, effectId, currentTime))
                {
                    continue;
                }
                
                if (cooldown > 0f)
                {
                    _cooldownManager.ApplyCooldown(targetId, sourceId, type, cooldown, effectId, currentTime);
                }
                
                effect.Apply(gameObject, hit);
            }
        }
    }
}