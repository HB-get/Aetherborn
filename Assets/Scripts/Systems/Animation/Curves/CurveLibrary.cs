using UnityEngine;

namespace Aetherborn.Systems.Animation
{
    /// <summary>
    /// Static singleton class to set animation curves in the inspector
    /// </summary>
    [CreateAssetMenu(fileName = "CurveLibrary", menuName = "Misc/CurveLibrary", order = 0)]
    public class CurveLibrary : ScriptableObject
    {
        [Header("Blend Curves")]
        public AnimationCurve linear;
        public AnimationCurve easeInOut;
        public AnimationCurve fastStart;
        public AnimationCurve fastEnd;
        public AnimationCurve overshoot;

        [Header("Impact Curves")]
        public AnimationCurve softImpact;
        public AnimationCurve heavyImpact;
        public AnimationCurve recoil;

    }

}