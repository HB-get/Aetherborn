using UnityEngine;

namespace Aetherborn.Features.Entities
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
        InteractStatus InteractStatus { get; set; }
        GameObject InteractTarget { get; set; }
    }
    
}