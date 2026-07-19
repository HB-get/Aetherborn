using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Configuration file storing values used by kinematics
    /// </summary>
    [CreateAssetMenu(fileName = "KinematicsController Config", menuName = "Config/KinematicsController Config", order = 0)]
    public class KinematicsConfig : ScriptableObject
    {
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