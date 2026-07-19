using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Leaf action state for when the character is executing a normal attack
    /// </summary>
    public class NormalAttack : AttackStateBase
    {
        

        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            attackTime = 0f;
            
            attack = AttackRegistry<PlayerAttacks>.GetAttack(PlayerAttacks.Normal);
        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            if (!Windup())
            {
                //frame.AnimationController.
                // Wind up animation
                return;
            }

            if (!Recover())
            {
                // Recover animation
                return;
            }

            attackTime += Time.deltaTime;
            if (attack == null || attackTime >= attack.Duration)
            {
                RequestExit = true;
                return;
            }
            
            frame.action.attack = attack;

            // Attack animation
        }
    }
}