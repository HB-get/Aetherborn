using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// A component of behaviour frames, communicates intent for motion
    /// </summary>
    public struct MotionIntent
    {
        public static MotionIntent Default => new MotionIntent()
        {
            IgnoreCollisions = false,
            IgnoreContacts = false,
            IgnoreGravity = false,
            IgnoreRotation = false,
            
            Gravity = 0,
            VerticalImpulse = 0,
            TargetHorizontal = Vector3.zero,
            TargetRotation = Vector3.zero,

            OverrideVelocity = Vector3.zero,
            OverrideVelocityLerp = 0,
            MaxAccel = 0,
            MaxDecel = 0
        };

        public bool IgnoreCollisions;
        public bool IgnoreContacts;
        public bool IgnoreGravity;
        public bool IgnoreRotation;

        public float Gravity;
        public float VerticalImpulse;
        public Vector3 TargetHorizontal;
        public Vector3 TargetRotation;

        public float MaxAccel;
        public float MaxDecel;
        public Vector3 OverrideVelocity;
        public float OverrideVelocityLerp;
    }
}