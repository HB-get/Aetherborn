using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public interface IAnimationContext
    {
        Vector3 HVelocity { get; }
        Vector3 Velocity { get; }
        bool IsGrounded { get; }
        GroundInfo Ground { get; }
        IMovingPlatform MovingPlatform { get; }
        LedgeStatus LedgeStatus { get; }
        bool HitLedge { get; }
        Vector3 LedgePoint { get; }
        float LedgeHeightDelta { get; }
        IAttack Attack { get; }
    }
}