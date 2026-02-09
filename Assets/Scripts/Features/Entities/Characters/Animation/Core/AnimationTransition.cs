using UnityEngine;

namespace Aetherborn
{
    public struct AnimationTransition
    {
        public AnimationClip Current;
        public AnimationClip Target;

        public AnimationCurve Curve;
        public float T { get; set; }
        public bool Active;

        public float Weight => Curve.Evaluate(T);
    }
}