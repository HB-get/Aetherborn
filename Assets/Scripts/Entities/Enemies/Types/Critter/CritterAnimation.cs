using UnityEngine;
using Aetherborn.Entities.Common;
using Aetherborn.Systems.Animation;

namespace Aetherborn.Entities.Enemies
{
    /// <summary>
    /// Controls animations for the Critter enemy type
    /// </summary>
    public class CritterAnimation : CharacterAnimationController<CritterPoses>, ICharacterAnimationController
    {
        public CritterAnimation(Animator animator, PoseLibrary<CritterPoses> poseLibrary) : base(animator, poseLibrary) { }

        protected override void SolvePose(IAnimationContext context, AnimationIntent intent)
        {
            
        }
    }
}
