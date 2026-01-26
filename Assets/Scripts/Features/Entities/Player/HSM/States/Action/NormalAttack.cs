using UnityEngine;
using Aetherborn.Features.Animation;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Leaf action state for when the character is executing a normal attack
    /// </summary>
    public class NormalAttack : State
    {
        private float _time;

        private IAttack _attack;

        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            _time = 0f;

            frame.Animation.Triggers.Add(new AnimationTrigger()
            {
                Name = "Action",
                Value = 1,
                Trigger = true
            });

            frame.Animation.Triggers.Add(new AnimationTrigger()
            {
                Name = "TriggerNumber",
                Value = 4,
                Trigger = true
            });

            _attack = AttackRegistry<PlayerAttacks>.GetAttack(PlayerAttacks.Normal);
        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            _time += Time.deltaTime;
            if (_time >= _attack.Duration || _attack == null)
            {
                RequestExit = true;
                return;
            }

            frame.Action.Attack = _attack;
        }
    }
}