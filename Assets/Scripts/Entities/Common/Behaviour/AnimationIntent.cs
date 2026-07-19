namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// A component of behaviour frames, communicates intent for animations
    /// </summary>
    public struct AnimationIntent
    {
        public static AnimationIntent Default => new AnimationIntent()
        {
            locomotion = LocomotionMode.Idle,
            locomotionSpeed = 0,
            urgency = 0,

            upperBodyLocked = false,
            allowStepping = false,
        };

        public LocomotionMode locomotion;
        public float locomotionSpeed;
        public float urgency;

        

        public bool upperBodyLocked;
        public bool allowStepping;
    }
}