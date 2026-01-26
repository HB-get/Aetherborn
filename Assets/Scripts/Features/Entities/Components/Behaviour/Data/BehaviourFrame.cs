using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Produced by behaviour controllers each physics frame to communicate intent
    /// </summary>
    public struct BehaviourFrame
    {
        public MotionIntent Motion;
        public AnimationIntent Animation;
        public ActionIntent Action;

        public static BehaviourFrame Default => new BehaviourFrame()
        {
            Motion = MotionIntent.Default,
            Animation = AnimationIntent.Default,
            Action = ActionIntent.Default,
        };
    }
}