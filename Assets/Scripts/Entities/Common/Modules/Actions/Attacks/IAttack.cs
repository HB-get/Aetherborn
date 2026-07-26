using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Interfaces for attacks that characters can use
    /// </summary>
    public interface IAttack
    {
        int InstanceId { get; set; }
        
        AttackKey Key { get; }
        float WindupTime { get; }
        float RecoverTime { get; }
        float Duration { get; }
        AnimationCurve MotionCurve { get; }
        List<ContactEffect> Effects { get; }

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