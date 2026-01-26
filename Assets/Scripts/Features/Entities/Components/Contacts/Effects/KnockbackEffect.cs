using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Contact effect for applying an impulse to a character
    /// </summary>
    [CreateAssetMenu(fileName = "Knockback", menuName = "Contact Effects/Knockback", order = 0)]
    public class KnockbackEffect : ContactEffect
    {
        [SerializeField] private float _power;
        [SerializeField] private float _duration;
        [SerializeField] private Vector3 _direction;
        [SerializeField] private float _cooldown;

        public KnockbackEffect(float power, float duration, Vector3 direction)
        {
            _power = power;
            _duration = duration;
            _direction = direction;
        }

        public override void Apply(GameObject gameObject, ContactHit hit)
        {
            if (gameObject.TryGetComponent<IInputProvider>(out var inputProvider))
            {
                var dir = _direction == Vector3.zero ? hit.Normal : _direction;
                inputProvider.Impulse = new Impulse(_power, dir, _duration);
            }
        }
    }
}