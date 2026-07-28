using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Interfaces for attacks that characters can use
    /// </summary>
    public interface IAttack
    {
        /// <summary>
        /// int representing this specific attack instance for a given entity, used for deduplication
        /// </summary>
        int InstanceId { get; set; }
        
        /// <summary>
        /// Uniquely represents the attack
        /// </summary>
        AttackKey Key { get; }
        
        /// <summary>
        /// Time in seconds an entity takes to wind up the attack
        /// </summary>
        float WindupTime { get; }
        
        /// <summary>
        /// Time in seconds an entity takes to recover from using the attack
        /// </summary>
        float RecoverTime { get; }
        
        /// <summary>
        /// Time in seconds the attack lasts for
        /// </summary>
        float Duration { get; }
        
        /// <summary>
        /// Curve describing the rate the attack progresses
        /// </summary>
        AnimationCurve MotionCurve { get; }
        
        /// <summary>
        /// What effects the attack has on things it hits
        /// </summary>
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