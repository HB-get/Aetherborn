using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public interface IBehaviourContext
    {
        Vector3 Up { get; }
        Vector3 NextPosition { get; }
        Vector3 Velocity { get; }
        bool IsGrounded { get; }
        CharacterConfig CConfig { get; }
        KinematicsConfig KConfig { get; }
        JumpState JumpState { get; set; }
        IAttack Attack { get; }
        InteractStatus InteractStatus { get; set; }
        GameObject InteractTarget { get; set; }
    }
    
}