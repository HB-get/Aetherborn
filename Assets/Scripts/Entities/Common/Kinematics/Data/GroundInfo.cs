using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Struct used to store data for the ground for a character
    /// </summary>
    public struct GroundInfo
    {
        public static GroundInfo Default => new GroundInfo(null, 0, Vector3.zero, Vector3.zero);

        public Collider Collider { get; }
        public float Distance { get; }
        public Vector3 Normal { get; }
        public Vector3 ClampDirection { get; }

        private GroundInfo(Collider collider, float distance, Vector3 normal, Vector3 clampDirection)
        {
            Collider = collider;
            Distance = distance;
            Normal = normal;
            ClampDirection = clampDirection;
        }
        
        public void SetGround(IKinematicsContext context, Collider collider = default, float distance = default,
            Vector3 normal = default, Vector3 clampDirection = default)
        {
            if (!collider)
            {
                context.IsGrounded = false;
                context.Ground = GroundInfo.Default;
                context.MovingPlatform = null;
            }
            else
            {
                if (context.Ground.Collider != collider)
                {
                    collider.gameObject.TryGetComponent(out IMovingPlatform platform);
                    context.MovingPlatform = platform;
                }

                context.IsGrounded = true;
                context.Ground = new GroundInfo(collider, distance, normal, clampDirection);
            }
        }
    }
}