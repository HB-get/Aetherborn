using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Configuration file storing values used by kinematics
    /// </summary>
    [CreateAssetMenu(fileName = "Kinematics Config", menuName = "Config/Kinematics Config", order = 0)]
    public class KinematicsConfig : ScriptableObject
    {
        [Header("Tweaks")]
        public float Tolerance = 0.05f;
        public float SkinWidth = 0.01f;
        public int MaxDepenetrationRecursions = 4;
        public float EarlyInputAllowance = 0.1f;
        public float WallAngle = 80f;
        public float SlideAngle = 60f;
        public float RoofAngle = 60f;

        [Header("Gravity")]
        public float GravityFall = 1f;
        public float GravityJumpUp = 1f;
        public float GravityJumpApex = .5f;
        public float GravityJumpDown = 1f;
        public float MaxFallSpeed = 30f;
        public float JumpApexYSpeed = 2f;

        [Header("Ground")]
        public float GroundClampLimit = 0.2f;
        public float VirtualLedgeWidthRatio = 0.5f;

        [Header("Turning")]
        public float PivotSpeed = 1f;
        public float TurnFaceSpeed = 30f;
        public float AirTurnFaceSpeed = 5f;
        public float MaxAccelerationTilt = 20f;
        public float MaxTiltSpeed = 16f;
        public float MinTiltSpeed = 8f;

        [Header("Stepping")]
        public float MaxStepUpHeightRatio = 0.3f;
        public float MaxStepDownHeightRatio = 0.5f;
        public float StepUpSpeed = 10f;
        public float StepDownSpeed = 10f;

        [Header("Braking")]
        public float AirBrake = 0.3f;
        public float GroundBrake = 2f;
    }
}