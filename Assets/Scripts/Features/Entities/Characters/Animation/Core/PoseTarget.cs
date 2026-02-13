using UnityEngine;

namespace Aetherborn.Features.Animation
{
    /// <summary>
    /// Represents a pose to transition to
    /// </summary>
    public struct PoseTarget
    {
        public AnimationClip Target;
        public AnimationCurve Curve;
        public float T { get; set; }
        public bool Active;

        public float Weight => Curve.Evaluate(T);
    }
}