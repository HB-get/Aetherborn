using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Contact effect for applying an impulse to a character
    /// </summary>
    [CreateAssetMenu(fileName = "Knockback", menuName = "Contact Effects/Knockback", order = 0)]
    public class KnockbackEffect : ContactEffect
    {
        [SerializeField] private float power;
        [SerializeField] private float duration;
        [SerializeField] private Vector3 direction;
        [SerializeField] private float cooldown;

        public KnockbackEffect(float power, float duration, Vector3 direction)
        {
            this.power = power;
            this.duration = duration;
            this.direction = direction;
        }

        public override void Apply(GameObject gameObject, ContactHit hit)
        {
            if (!gameObject.TryGetComponent<IInputProvider>(out IInputProvider inputProvider))
            {
                return;
            }

            Vector3 dir = direction == Vector3.zero ? hit.normal : direction;
            inputProvider.Impulse = new Impulse(power, dir, duration);
        }
    }
}