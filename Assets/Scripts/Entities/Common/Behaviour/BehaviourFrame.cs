namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Produced by behaviour controllers each physics frame to communicate intent
    /// </summary>
    public struct BehaviourFrame
    {
        public MotionIntent motion;
        public AnimationIntent animation;
        public ActionIntent action;

        public static BehaviourFrame Default => new BehaviourFrame()
        {
            motion = MotionIntent.Default,
            animation = AnimationIntent.Default,
            action = ActionIntent.Default,
        };
    }
}