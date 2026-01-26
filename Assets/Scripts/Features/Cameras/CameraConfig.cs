using UnityEngine;

namespace Aetherborn.Features.Cameras
{
    /// <summary>
    /// Configuration values to tweak camera behaviour
    /// </summary>
    [CreateAssetMenu(fileName = "CameraConfig", menuName = "Config/CameraConfig", order = 0)]
    public class CameraConfig : ScriptableObject
    {
        public float ZoomSpeed = 120f;
        public float MinZoom = 4f;
        public float MaxZoom = 10f;
        public float MovementSpeedV = 8f;
        public float MovementSpeedH = 20f;
        public float MinHeight = 0f;
        public float MaxHeight = 10f;
        public float FollowClearRotationAdjustment = 2f;
        public float ObstructionCheckRadius = 2f;
        public float ObstructionCheckStartDistance = 2f;
        public float CollisionRadius = 1f;
        public int MaxCollisionDepth = 2;
        public float FreeSmoothTime = 0.2f;
        public float FollowSmoothTime = 0.5f;
    }
}