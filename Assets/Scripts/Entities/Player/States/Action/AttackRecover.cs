using Aetherborn.Entities.Common;
using UnityEngine;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Action state for when the character is attacking
    /// </summary>
    public class AttackRecover : State<PlayerInput>
    {
        protected override ControlPriority LockedInterruptPriority => ControlPriority.Medium;
        private float _timer;
        
        protected override void OnEnter(CharacterContext ctx, PlayerInput input)
        {
            _timer = 0f;
            
            LockState();
        }

        protected override void OnExit(CharacterContext ctx, PlayerInput input)
        {

        }

        protected override void OnUpdate(CharacterContext ctx, PlayerInput input)
        {
            ctx.Frame.ActionIntent.Type = ActionType.AttackRecover;
            _timer += Time.fixedDeltaTime;
            ctx.Frame.ActionIntent.Progress = Mathf.Clamp01(_timer / ctx.Status.Attack.RecoverTime);
            
            // ReSharper disable once InvertIf
            if (_timer >= ctx.Status.Attack.RecoverTime)
            {

                ctx.Frame.ActionIntent.Type = ActionType.AttackConclude;
                UnlockState();
            }
        }
    }
}