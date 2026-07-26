using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Motion state for when the character is airborne
    /// </summary>
    public class Airborne : State<PlayerInput>
    {

        protected override void OnEnter(CharacterContext ctx, PlayerInput input)
        {

        }

        protected override void OnExit(CharacterContext ctx, PlayerInput input)
        {

        }

        protected override void OnUpdate(CharacterContext ctx, PlayerInput input)
        {
            GetNextJumpState(ctx);
            SetGravity(ctx);

            ctx.Frame.MotionIntent.MaxDecel = ctx.Config.airBrake;
        }

        private void GetNextJumpState(CharacterContext ctx)
        {
            float verticalSpeed = Vector3.Dot(ctx.Status.Velocity, Vector3.up);
            if (ctx.Status.IsGrounded && ctx.Status.JumpState != JumpState.Up)
            {
                if (verticalSpeed <= ctx.Config.tolerance)
                {
                    ctx.Status.JumpState = JumpState.None;
                }
                return;
            }
            
            ctx.Status.JumpState = ctx.Status.JumpState switch
            {
                JumpState.Up when Mathf.Abs(verticalSpeed) < ctx.Config.jumpApexYSpeed => JumpState.Apex,
                JumpState.Apex when verticalSpeed < -ctx.Config.jumpApexYSpeed => JumpState.Down,
                _ => ctx.Status.JumpState,
            };
        }

        private void SetGravity(CharacterContext ctx)
        {
            ctx.Frame.MotionIntent.Gravity = ctx.Status.JumpState switch
            {
                JumpState.Up => ctx.Config.gravityJumpUp,
                JumpState.Apex => ctx.Config.gravityJumpApex,
                JumpState.Down => ctx.Config.gravityJumpDown,
                _ => ctx.Config.gravityFall,
            };
        }
    }

}