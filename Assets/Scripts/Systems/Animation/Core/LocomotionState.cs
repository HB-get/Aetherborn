namespace Aetherborn.Systems.Animation
{
    /// <summary>
    /// Stores state values for the locomotion layer for character animation controllers
    /// </summary>
    public struct LocomotionState
    {
        public LocomotionType LocomotionType { get; set; }
        public float Phase { get; set; }
        public float Speed { get; set; }
        public bool Grounded { get; set; }
        
        public LocomotionState(LocomotionType locomotionType, float phase, float speed, bool grounded)
        {
            LocomotionType = locomotionType;
            Phase = phase;
            Speed = speed;
            Grounded = grounded;
        }
    }
}