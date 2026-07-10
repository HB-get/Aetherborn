using Aetherborn.Systems.Animation;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Used by characters to control animations
    /// </summary>
    public interface ICharacterAnimationController
    {
        /// <summary>
        /// Update animations for the current physics frame
        /// </summary>
        public void Tick(IAnimationContext context, AnimationIntent intent);
    }
}