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
        [field: SerializeField] public AnimationCurve Linear { get; private set; }
        [field: SerializeField] public AnimationCurve EaseInOut { get; private set; }
        [field: SerializeField] public AnimationCurve FastStart { get; private set; }
        [field: SerializeField] public AnimationCurve FastEnd { get; private set; }
        [field: SerializeField] public AnimationCurve Overshoot { get; private set; }

        [Header("Impact Curves")]
        [field: SerializeField] public AnimationCurve SoftImpact { get; private set; }
        [field: SerializeField] public AnimationCurve HeavyImpact { get; private set; }
        [field: SerializeField] public AnimationCurve Recoil { get; private set; }

    }

}