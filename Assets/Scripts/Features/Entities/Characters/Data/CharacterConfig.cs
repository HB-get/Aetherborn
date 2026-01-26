using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Configuration values to tweak behaviour for a character
    /// </summary>
    [CreateAssetMenu(fileName = "Character Config", menuName = "Config/Character", order = 0)]
    public class CharacterConfig : ScriptableObject
    {
        [Header("Entity Settings")]
        public float Radius = 0.5f;
        public float Height = 2f;

        [Header("Jump")]
        public float JumpImpulse = 20f;
        public float WallJumpYPower = 12f;

        [Header("Locomotion")]
        public float WalkAccel = 2f;
        public float SprintAccel = 6f;
        public float AirAccel = 0.2f;
        public float MaxWalkSpeed = 10f;
        public float MaxSprintSpeed = 16f;
        public float MaxAirSpeed = 8f;
    }
}