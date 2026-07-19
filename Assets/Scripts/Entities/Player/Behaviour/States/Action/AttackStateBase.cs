using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// The top-level state for the hierarchical state machine, contains no logic of its own
    /// </summary>
    public class AttackStateBase : State
    {
        protected float attackTime;

        protected IAttack attack;

        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override bool Windup()
        {
            windupTimer += Time.deltaTime;
            return windupTimer > attack.WindupTime;
        }

        protected override bool Recover()
        {
            recoverTimer += Time.deltaTime;
            return recoverTimer > attack.RecoverTime;
        }
    }
}