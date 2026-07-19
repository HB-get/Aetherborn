using UnityEngine;

namespace Aetherborn.Systems.Cameras
{
    /// <summary>
    /// Configuration values to tweak camera behaviour
    /// </summary>
    [CreateAssetMenu(fileName = "CameraConfig", menuName = "Config/CameraConfig", order = 0)]
    public class CameraConfig : ScriptableObject
    {
        public float zoomSpeed = 120f;
        public float minZoom = 4f;
        public float maxZoom = 10f;
        public float movementSpeedV = 8f;
        public float movementSpeedH = 20f;
        public float minHeight = 0f;
        public float maxHeight = 10f;
        public float followClearRotationAdjustment = 2f;
        public float obstructionCheckRadius = 2f;
        public float obstructionCheckStartDistance = 2f;
        public float collisionRadius = 1f;
        public int maxCollisionDepth = 2;
        public float freeSmoothTime = 0.2f;
        public float followSmoothTime = 0.5f;
    }
}