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
        [field: SerializeField] public float Radius {get; private set; } = 0.5f;
        [field: SerializeField] public float Height {get; private set; } = 1.6f;

        [Header("Jump")]
        [field: SerializeField] public float JumpImpulse {get; private set; } = 20f;
        [field: SerializeField] public float WallJumpYPower {get; private set; } = 12f;

        [Header("Locomotion")]
        [field: SerializeField] public float WalkAccel {get; private set; } = 2f;
        [field: SerializeField] public float SprintAccel {get; private set; } = 6f;
        [field: SerializeField] public float AirAccel {get; private set; } = 0.2f;
        [field: SerializeField] public float MaxWalkSpeed {get; private set; } = 10f;
        [field: SerializeField] public float MaxSprintSpeed {get; private set; } = 16f;
        [field: SerializeField] public float MaxAirSpeed {get; private set; } = 8f;
        
        [Header("Tweaks")]
        [field: SerializeField] public float Tolerance {get; private set; } = 0.05f;
        [field: SerializeField] public float SkinWidth {get; private set; } = 0.01f;
        [field: SerializeField] public int MaxDepenetrationRecursions {get; private set; } = 4;
        [field: SerializeField] public float EarlyInputAllowance {get; private set; } = 0.1f;
        [field: SerializeField] public float WallAngle {get; private set; } = 80f;
        [field: SerializeField] public float SlideAngle {get; private set; } = 60f;
        [field: SerializeField] public float RoofAngle {get; private set; } = 60f;

        [Header("Gravity")]
        [field: SerializeField] public float GravityFall {get; private set; } = 1f;
        [field: SerializeField] public float GravityJumpUp {get; private set; } = 1f;
        [field: SerializeField] public float GravityJumpApex {get; private set; } = .5f;
        [field: SerializeField] public float GravityJumpDown {get; private set; } = 1f;
        [field: SerializeField] public float MaxFallSpeed {get; private set; } = 30f;
        [field: SerializeField] public float JumpApexYSpeed {get; private set; } = 2f;

        [Header("Ground")]
        [field: SerializeField] public float GroundClampLimit {get; private set; } = 0.2f;
        [field: SerializeField] public float VirtualLedgeWidthRatio {get; private set; } = 0.5f;

        [Header("Turning")]
        [field: SerializeField] public float PivotSpeed {get; private set; } = 1f;
        [field: SerializeField] public float TurnFaceSpeed {get; private set; } = 30f;
        [field: SerializeField] public float AirTurnFaceSpeed {get; private set; } = 5f;
        [field: SerializeField] public float MaxAccelerationTilt {get; private set; } = 20f;
        [field: SerializeField] public float MaxTiltSpeed {get; private set; } = 16f;
        [field: SerializeField] public float MinTiltSpeed {get; private set; } = 8f;

        [Header("Stepping")]
        [field: SerializeField] public float MaxStepUpHeightRatio {get; private set; } = 0.3f;
        [field: SerializeField] public float MaxStepDownHeightRatio {get; private set; } = 0.5f;
        [field: SerializeField] public float StepUpSpeed {get; private set; } = 10f;
        [field: SerializeField] public float StepDownSpeed {get; private set; } = 10f;

        [Header("Braking")]
        [field: SerializeField] public float AirBrake {get; private set; } = 0.3f;
        [field: SerializeField] public float GroundBrake {get; private set; } = 2f;
    }
}