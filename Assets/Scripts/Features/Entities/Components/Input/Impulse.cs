using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Data structure for an impulse that can be applied to a character
    /// </summary>
    public struct Impulse
    {
        public static Impulse Default => new Impulse()
        {
            Power = 0,
            Direction = Vector3.zero,
            Duration = 0,
        };

        public float Power;
        public Vector3 Direction;
        public float Duration;

        public Impulse(float power, Vector3 direction, float duration)
        {
            Power = power;
            Direction = direction;
            Duration = duration;
        }
    }
}