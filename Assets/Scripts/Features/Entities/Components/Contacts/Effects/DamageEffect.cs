using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Contact effect for applying damage to a health component
    /// </summary>
    [CreateAssetMenu(fileName = "Damage", menuName = "Contact Effects/Damage", order = 0)]
    public class DamageEffect : ContactEffect
    {
        [SerializeField] private float _amount;

        public override bool CanApply(ContactSourceTypes other)
        {
            return base.CanApply(other) && true;
        }

        public override void Apply(GameObject gameObject, ContactHit hit)
        {
            if (gameObject.TryGetComponent<Health>(out var health))
            {
                health.TakeDamage(_amount);
            }
        }
    }
}