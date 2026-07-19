using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Configuration values to tweak behaviour for a character
    /// </summary>
    [CreateAssetMenu(fileName = "Character Config", menuName = "Config/Character", order = 0)]
    public class CharacterConfig : ScriptableObject
    {
        [Header("Entity Settings")]
        public float radius = 0.5f;
        public float height = 2f;

        [Header("Jump")]
        public float jumpImpulse = 20f;
        public float wallJumpYPower = 12f;

        [Header("Locomotion")]
        public float walkAccel = 2f;
        public float sprintAccel = 6f;
        public float airAccel = 0.2f;
        public float maxWalkSpeed = 10f;
        public float maxSprintSpeed = 16f;
        public float maxAirSpeed = 8f;
    }
}