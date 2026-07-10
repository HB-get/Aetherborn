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
            AttackTime = 0f;

            Attack = AttackRegistry<PlayerAttacks>.GetAttack(PlayerAttacks.Normal);
        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            if (!Windup())
            {
                //frame.Animation.
                // Wind up animation
                return;
            }

            if (!Recover())
            {
                // Recover animation
                return;
            }

            AttackTime += Time.deltaTime;
            if (Attack == null || AttackTime >= Attack.Duration)
            {
                RequestExit = true;
                return;
            }

            frame.Action.Attack = Attack;

            // Attack animation
        }
    }
}