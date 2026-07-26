using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Struct used to store data for the ground for a character
    /// </summary>
    public struct GroundInfo
    {
        public static GroundInfo Default => new (null, 0, Vector3.zero, Vector3.zero);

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
        
        public void SetGround(CharacterContext ctx, Collider collider = null, float distance = 0f,
            Vector3 normal = default, Vector3 clampDirection = default)
        {
            if (!collider)
            {
                ctx.Status.IsGrounded = false;
                ctx.Status.Ground = Default;
                ctx.Status.MovingPlatform = null;
            }
            else
            {
                if (ctx.Status.Ground.Collider != collider)
                {
                    collider.gameObject.TryGetComponent(out IMovingPlatform platform);
                    ctx.Status.MovingPlatform = platform;
                }

                ctx.Status.IsGrounded = true;
                ctx.Status.Ground = new GroundInfo(collider, distance, normal, clampDirection);
            }
        }
    }
}