using UnityEngine;

namespace Aetherborn.Systems.Animation
{
    /// <summary>
    /// Represents a pose to transition to
    /// </summary>
    public struct PoseTarget
    {
        public AnimationClip Target { get; set; }
        public AnimationCurve Curve { get; set; }
        public float Time { get; set; }
        public bool Active { get; set; }

        public float Weight => Curve.Evaluate(Time);
    }
}