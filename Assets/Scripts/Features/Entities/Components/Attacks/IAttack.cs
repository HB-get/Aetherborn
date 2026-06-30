using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Interfaces for attacks that characters can use
    /// </summary>
    public interface IAttack
    {
        List<ContactEffect> Effects { get; }
        int InstanceId { get; set; }
        float WindupTime { get; }
        float RecoverTime { get; }
        float Duration { get; }
        float Force { get; }
        AnimationCurve MotionCurve { get; }

        /// <summary>
        /// Get the origin position for the attack at the given time
        /// </summary>
        Vector3 GetWeaponLocalOffset(float t);

        /// <summary>
        /// Get the current rotation of the attack at the given time
        /// </summary>
        Quaternion GetWeaponLocalRotation(float t);

        /// <summary>
        /// Get the size of the weapon's hitbox at the given time
        /// </summary>
        Vector3 GetHitboxSize(float t);

    }
}