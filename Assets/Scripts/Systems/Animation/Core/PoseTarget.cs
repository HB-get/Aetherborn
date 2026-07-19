using UnityEngine;

namespace Aetherborn.Systems.Animation
{
    /// <summary>
    /// Represents a pose to transition to
    /// </summary>
    public struct PoseTarget
    {
        public AnimationClip target;
        public AnimationCurve curve;
        public float T { get; set; }
        public bool active;

        public float Weight => curve.Evaluate(T);
    }
}