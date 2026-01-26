using UnityEngine;
using System.Collections.Generic;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Horizontal slash attack
    /// </summary>
    [System.Serializable]
    [CreateAssetMenu(fileName = "Attack1", menuName = "Attacks/Attack1", order = 0)]
    public class Attack1 : Attack<PlayerAttacks>
    {
        public Attack1()
        { 
            MotionCurve = AnimationCurve.EaseInOut(0, -0.5f, 1, 0.5f);
        }

        public override Vector3 GetHitboxSize(float t)
        {
            float scale = 1.5f + Mathf.Sin(t * Mathf.PI) * 0.2f;
            return new Vector3(0.05f, 0.05f, scale);
        }

        public override Vector3 GetWeaponLocalOffset(float t)
        {
            float sideOffset = MotionCurve.Evaluate(t); // -0.5 → 0.5
            float forward = Mathf.Sin(t * Mathf.PI) * 0.8f; // push forward mid-swing

            return new Vector3(sideOffset, 0.9f, forward);
        }

        public override Quaternion GetWeaponLocalRotation(float t)
        {
            float angle = Mathf.Lerp(-70f, 70f, t);
            return Quaternion.Euler(0f, angle, 0f);
        }
    }
}