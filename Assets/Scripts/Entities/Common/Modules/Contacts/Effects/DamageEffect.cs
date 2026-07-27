using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Contact effect for applying damage to a health component
    /// </summary>
    [CreateAssetMenu(fileName = "Attack Damage", menuName = "Attack Effects/Damage", order = 0)]
    public class DamageEffect : ContactEffect
    {
        [SerializeField] private float amount;

        public override void Apply(GameObject gameObject, ContactHit hit)
        {
            if (gameObject.TryGetComponent(out IDamageable damageable))
            {
                damageable.ApplyDamage(amount);
            }
        }
    }
}