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
        public float height = 1.6f;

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
        
        [Header("Tweaks")]
        public float tolerance = 0.05f;
        public float skinWidth = 0.01f;
        public int maxDepenetrationRecursions = 4;
        public float earlyInputAllowance = 0.1f;
        public float wallAngle = 80f;
        public float slideAngle = 60f;
        public float roofAngle = 60f;

        [Header("Gravity")]
        public float gravityFall = 1f;
        public float gravityJumpUp = 1f;
        public float gravityJumpApex = .5f;
        public float gravityJumpDown = 1f;
        public float maxFallSpeed = 30f;
        public float jumpApexYSpeed = 2f;

        [Header("Ground")]
        public float groundClampLimit = 0.2f;
        public float virtualLedgeWidthRatio = 0.5f;

        [Header("Turning")]
        public float pivotSpeed = 1f;
        public float turnFaceSpeed = 30f;
        public float airTurnFaceSpeed = 5f;
        public float maxAccelerationTilt = 20f;
        public float maxTiltSpeed = 16f;
        public float minTiltSpeed = 8f;

        [Header("Stepping")]
        public float maxStepUpHeightRatio = 0.3f;
        public float maxStepDownHeightRatio = 0.5f;
        public float stepUpSpeed = 10f;
        public float stepDownSpeed = 10f;

        [Header("Braking")]
        public float airBrake = 0.3f;
        public float groundBrake = 2f;
    }
}