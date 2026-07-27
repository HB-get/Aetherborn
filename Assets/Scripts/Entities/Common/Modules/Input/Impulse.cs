using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Data structure for an impulse that can be applied to a character
    /// </summary>
    public struct Impulse
    {
        public static Impulse Default => new(0, Vector3.zero, 0);
        
        public float Power { get; }
        public Vector3 Direction { get; }
        public float Duration { get; }

        public Impulse(float power, Vector3 direction, float duration)
        {
            Power = power;
            Direction = direction;
            Duration = duration;
        }
    }
}