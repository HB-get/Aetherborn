using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public interface IKinematicsContext :
        ISpatialContext,
        IVelocityContext,
        IWallContext,
        IMotionQuery,
        IGroundContext,
        ICollisionContext,
        ICharacterConfigContext,
        IKinematicsConfigContext,
        IJumpStateContext,
        ILedgeContext
    {
        // Velocity
        new Vector3 NextPosition { get; set; }
        new Quaternion NextRotation { get; set; }
        new Vector3 StartPosition { get; set; }
        new Quaternion StartRotation { get; set; }
        new Vector3 Forward { get; set; }

        // Spatial
        new Vector3 FrameVelocity { get; set; }
        new Vector3 HVelocity { get; set; }
        new Vector3 VVelocity { get; set; }

        // Ground
        new bool IsGrounded { get; set; }
        new GroundInfo Ground { get; set; }
        new IMovingPlatform MovingPlatform { get; set; }

        new LedgeStatus LedgeStatus { get; set; }
        new bool HitLedge { get; set; }
        new Vector3 LedgePoint { get; set; }
        new float LedgeHeightDelta { get; set; }
    }

}