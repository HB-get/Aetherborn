using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public interface IKinematicsContext
    {
        Vector3 NextPosition { get; set; }
        Quaternion NextRotation { get; set; }
        Vector3 StartPosition { get; set; }
        Quaternion StartRotation { get; set; }
        Vector3 Up { get; set; }
        Vector3 Forward { get; set; }
        List<MotionSegment> MotionPath { get; }
        Vector3 Velocity { get; }
        Vector3 FrameVelocity { get; set; }
        Vector3 HVelocity { get; set; }
        Vector3 VVelocity { get; set; }
        bool IsGrounded { get; set; }
        GroundInfo Ground { get; set; }
        IMovingPlatform MovingPlatform { get; set; }
        WallStatus WallStatus { get; set; }
        LedgeStatus LedgeStatus { get; set; }
        bool HitLedge { get; set; }
        Vector3 LedgePoint { get; set; }
        float LedgeHeightDelta { get; set; }
        Collider Collider { get; }
        List<ContactHit> ContactHits { get; }
        JumpState JumpState { get; set; }
        CharacterConfig CConfig { get; }
        KinematicsConfig KConfig { get; }
    }

}