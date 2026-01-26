using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Motion state for when the character is airborne
    /// </summary>
    public class Airborne : State
    {

        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            GetNextJumpStage(context);
            SetGravity(context, ref frame);

            frame.Motion.MaxDecel = context.KConfig.AirBrake;
        }

        private void GetNextJumpStage(IBehaviourContext context)
        {
            var verticalSpeed = Vector3.Dot(context.Velocity, context.Up);
            if (context.IsGrounded && context.JumpStage != JumpStatus.Up)
            {
                if (verticalSpeed <= context.KConfig.Tolerance)
                {
                    context.JumpStage = JumpStatus.None;
                }
                return;
            }
            
            context.JumpStage = context.JumpStage switch
            {
                JumpStatus.Up when Mathf.Abs(verticalSpeed) < context.KConfig.JumpApexYSpeed => JumpStatus.Apex,
                JumpStatus.Apex when verticalSpeed < -context.KConfig.JumpApexYSpeed => JumpStatus.Down,
                _ => context.JumpStage
            };
        }

        private void SetGravity(IBehaviourContext context, ref BehaviourFrame frame)
        {
            frame.Motion.Gravity = context.JumpStage switch
            {
                (JumpStatus.Up) => context.KConfig.GravityJumpUp,
                (JumpStatus.Apex) => context.KConfig.GravityJumpApex,
                (JumpStatus.Down) => context.KConfig.GravityJumpDown,
                _ => context.KConfig.GravityFall
            };
        }
    }

}