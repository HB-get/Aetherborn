using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// The top-level state for the hierarchical state machine, contains no logic of its own
    /// </summary>
    public class AttackStateBase : State
    {
        protected float AttackTime;

        protected IAttack Attack;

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
            WindupTimer += Time.deltaTime;
            return WindupTimer > Attack.WindupTime;
        }

        protected override bool Recover()
        {
            RecoverTimer += Time.deltaTime;
            return RecoverTimer > Attack.RecoverTime;
        }
    }
}