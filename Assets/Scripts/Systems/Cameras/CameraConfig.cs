using UnityEngine;

namespace Aetherborn.Systems.Cameras
{
    /// <summary>
    /// Configuration values to tweak camera behaviour
    /// </summary>
    [CreateAssetMenu(fileName = "CameraConfig", menuName = "Config/CameraConfig", order = 0)]
    public class CameraConfig : ScriptableObject
    {
        [field: SerializeField] public float ZoomSpeed {get; private set; } = 120f;
        [field: SerializeField] public float MinZoom {get; private set; } = 4f;
        [field: SerializeField] public float MaxZoom {get; private set; } = 10f;
        [field: SerializeField] public float MovementSpeedV {get; private set; } = 8f;
        [field: SerializeField] public float MovementSpeedH {get; private set; } = 20f;
        [field: SerializeField] public float MinHeight { get; private set; } = 0f;
        [field: SerializeField] public float MaxHeight {get; private set; } = 10f;
        [field: SerializeField] public float FollowClearRotationAdjustment {get; private set; } = 2f;
        [field: SerializeField] public float ObstructionCheckRadius {get; private set; } = 2f;
        [field: SerializeField] public float ObstructionCheckStartDistance {get; private set; } = 2f;
        [field: SerializeField] public float CollisionRadius {get; private set; } = 1f;
        [field: SerializeField] public int MaxCollisionDepth {get; private set; } = 2;
        [field: SerializeField] public float FreeSmoothTime {get; private set; } = 0.2f;
        [field: SerializeField] public float FollowSmoothTime {get; private set; } = 0.5f;
    }
}