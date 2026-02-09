using UnityEngine;

namespace Aetherborn.Features.Entities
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
