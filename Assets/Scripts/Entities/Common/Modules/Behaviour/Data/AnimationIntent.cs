namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// A component of behaviour frames, communicates intent for animations
    /// </summary>
    public class AnimationIntent
    {
        public LocomotionMode Locomotion { get; set; }
        public float LocomotionSpeed { get; set; }
        public float Urgency { get; set; }

        public bool UpperBodyLocked { get; set; }
        public bool AllowStepping { get; set; }
        
        public void Reset()
        {
            Locomotion = LocomotionMode.Idle;
            LocomotionSpeed = 0;
            Urgency = 0;

            UpperBodyLocked = false;
            AllowStepping = false;
        }
    }
}