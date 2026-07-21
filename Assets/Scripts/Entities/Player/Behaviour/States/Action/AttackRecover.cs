using Aetherborn.Entities.Common;
using UnityEngine;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Action state for when the character is attacking
    /// </summary>
    public class AttackRecover : State
    {
        protected override ControlPriority LockedInterruptPriority => ControlPriority.Medium;
        private float _timer;
        
        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            _timer = 0f;
            
            LockState();
        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            frame.action.type = ActionType.AttackRecover;
            _timer += Time.deltaTime;
            frame.action.progress = Mathf.Clamp01(_timer / context.Attack.RecoverTime);
            
            // ReSharper disable once InvertIf
            if (_timer >= context.Attack.RecoverTime)
            {

                frame.action.type = ActionType.AttackConclude;
                UnlockState();
            }
        }
    }
}