using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// A component of behaviour frames, communicates intent for motion
    /// </summary>
    public class MotionIntent
    {
        public bool IgnoreCollisions { get; set; }
        public bool IgnoreContacts { get; set; }
        public bool IgnoreGravity { get; set; }
        public bool IgnoreRotation { get; set; }

        public float Gravity { get; set; }
        public float VerticalImpulse { get; set; }
        public Vector3 TargetHorizontal { get; set; }
        public Vector3 TargetRotation { get; set; }

        public float MaxAccel { get; set; }
        public float MaxDecel { get; set; }
        public Vector3 OverrideVelocity { get; set; }
        public float OverrideVelocityLerp { get; set; }
        
        public void Reset()
        {
            IgnoreCollisions = false;
            IgnoreContacts = false;
            IgnoreGravity = false;
            IgnoreRotation = false;

            Gravity = 0;
            VerticalImpulse = 0;
            TargetHorizontal = Vector3.zero;
            TargetRotation = Vector3.zero;

            OverrideVelocity = Vector3.zero;
            OverrideVelocityLerp = 0;
            MaxAccel = 0;
            MaxDecel = 0;
        }
    }
}