using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// A component of behaviour frames, communicates intent for motion
    /// </summary>
    public struct MotionIntent
    {
        public static MotionIntent Default => new ()
        {
            ignoreCollisions = false,
            ignoreContacts = false,
            ignoreGravity = false,
            ignoreRotation = false,
            
            gravity = 0,
            verticalImpulse = 0,
            targetHorizontal = Vector3.zero,
            targetRotation = Vector3.zero,

            overrideVelocity = Vector3.zero,
            overrideVelocityLerp = 0,
            maxAccel = 0,
            maxDecel = 0,
        };

        public bool ignoreCollisions;
        public bool ignoreContacts;
        public bool ignoreGravity;
        public bool ignoreRotation;

        public float gravity;
        public float verticalImpulse;
        public Vector3 targetHorizontal;
        public Vector3 targetRotation;

        public float maxAccel;
        public float maxDecel;
        public Vector3 overrideVelocity;
        public float overrideVelocityLerp;
    }
}