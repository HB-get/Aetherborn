using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// A component of behaviour frames, communicates intent for animations
    /// </summary>
    public struct AnimationIntent
    {
        public static AnimationIntent Default => new AnimationIntent()
        {
            Locomotion = LocomotionMode.Idle,
            LocomotionSpeed = 0,
            Urgency = 0,

            UpperBodyLocked = false,
            AllowStepping = false,
        };

        public LocomotionMode Locomotion;
        public float LocomotionSpeed;
        public float Urgency;

        

        public bool UpperBodyLocked;
        public bool AllowStepping;
    }
}