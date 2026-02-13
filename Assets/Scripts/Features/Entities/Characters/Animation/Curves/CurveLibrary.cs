using UnityEngine;

namespace Aetherborn.Features.Animation
{
    /// <summary>
    /// Static singleton class to set animation curves in the inspector
    /// </summary>
    public class CurveLibrary : MonoBehaviour
    {
        public static CurveLibrary Instance;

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

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

}