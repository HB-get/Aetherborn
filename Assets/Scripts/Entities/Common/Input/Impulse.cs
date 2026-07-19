using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Data structure for an impulse that can be applied to a character
    /// </summary>
    public struct Impulse
    {
        public static Impulse Default => new Impulse()
        {
            power = 0,
            direction = Vector3.zero,
            duration = 0,
        };

        public float power;
        public Vector3 direction;
        public float duration;

        public Impulse(float power, Vector3 direction, float duration)
        {
            this.power = power;
            this.direction = direction;
            this.duration = duration;
        }
    }
}