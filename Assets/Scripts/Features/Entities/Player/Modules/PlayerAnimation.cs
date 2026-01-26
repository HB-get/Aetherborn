using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Controls animation for the Player
    /// </summary>
    public class PlayerAnimation : ICharacterAnimationController
    {
        private Animator _animator;

        public PlayerAnimation(Animator animator)
        {
            _animator = animator;
        }

        public void Tick(IAnimationContext context, AnimationIntent intent)
        {
            foreach (var trigger in intent.Triggers)
            {
                _animator.SetInteger(trigger.Name, trigger.Value);
                if (trigger.Trigger)
                {
                    _animator.SetTrigger("Trigger");
                }
            }
        }
    }
}
