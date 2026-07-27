using Aetherborn.Core.Events;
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
        [SerializeField] private Vector3 direction;
        [SerializeField] private float duration;
        [SerializeField] private float cooldown;

        public override void Apply(GameObject gameObject, ContactHit hit)
        {
            if (!gameObject.TryGetComponent(out IEventBus eventBus))
            {
                return;
            }

            Vector3 dir = direction == Vector3.zero ? hit.Normal : direction;
            eventBus.Publish(new ImpulseAppliedEvent(
                gameObject,
                new Impulse(power, dir, duration)
                ));
        }
    }
}