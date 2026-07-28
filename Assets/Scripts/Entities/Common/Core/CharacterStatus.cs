using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Contains persistent state data for characters
    /// </summary>
    public class CharacterStatus
    {
        // --- Spatial ---
        public Vector3 Forward { get; set; } = Vector3.forward;
        
        public Vector3 HVelocity { get; set; } = Vector3.zero;
        public Vector3 VVelocity { get; set; } = Vector3.zero;
        public Vector3 Velocity => HVelocity + VVelocity;
        
        // --- Grounding ---
        public bool IsGrounded { get; set; } = true;
        public GroundInfo Ground { get; set; } = GroundInfo.Default;
        public IMovingPlatform MovingPlatform { get; set; }
        
        // --- Wall ---
        public WallStatus WallStatus { get; set; } = WallStatus.None;

        // --- Ledge ---
        public LedgeStatus LedgeStatus { get; set; } = LedgeStatus.None;
        
        // --- Gameplay state ---
        public JumpState JumpState { get; set; } = JumpState.None;
        public IAttack Attack { get; set; }
        public GameObject InteractTarget { get; set; }
    }
}