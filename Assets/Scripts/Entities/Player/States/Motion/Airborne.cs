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

            ctx.Frame.MotionIntent.MaxDecel = ctx.Config.AirBrake;
        }

        private void GetNextJumpState(CharacterContext ctx)
        {
            float verticalSpeed = Vector3.Dot(ctx.Status.Velocity, Vector3.up);
            if (ctx.Status.IsGrounded && ctx.Status.JumpState != JumpState.Up)
            {
                if (verticalSpeed <= ctx.Config.Tolerance)
                {
                    ctx.Status.JumpState = JumpState.None;
                }
                return;
            }
            
            ctx.Status.JumpState = ctx.Status.JumpState switch
            {
                JumpState.Up when Mathf.Abs(verticalSpeed) < ctx.Config.JumpApexYSpeed => JumpState.Apex,
                JumpState.Apex when verticalSpeed < -ctx.Config.JumpApexYSpeed => JumpState.Down,
                _ => ctx.Status.JumpState,
            };
        }

        private void SetGravity(CharacterContext ctx)
        {
            ctx.Frame.MotionIntent.Gravity = ctx.Status.JumpState switch
            {
                JumpState.Up => ctx.Config.GravityJumpUp,
                JumpState.Apex => ctx.Config.GravityJumpApex,
                JumpState.Down => ctx.Config.GravityJumpDown,
                _ => ctx.Config.GravityFall,
            };
        }
    }

}