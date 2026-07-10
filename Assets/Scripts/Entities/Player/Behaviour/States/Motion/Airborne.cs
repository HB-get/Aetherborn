using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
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
            GetNextJumpState(context);
            SetGravity(context, ref frame);

            frame.Motion.MaxDecel = context.KConfig.AirBrake;
        }

        private void GetNextJumpState(IBehaviourContext context)
        {
            var verticalSpeed = Vector3.Dot(context.Velocity, context.Up);
            if (context.IsGrounded && context.JumpState != JumpState.Up)
            {
                if (verticalSpeed <= context.KConfig.Tolerance)
                {
                    context.JumpState = JumpState.None;
                }
                return;
            }
            
            context.JumpState = context.JumpState switch
            {
                JumpState.Up when Mathf.Abs(verticalSpeed) < context.KConfig.JumpApexYSpeed => JumpState.Apex,
                JumpState.Apex when verticalSpeed < -context.KConfig.JumpApexYSpeed => JumpState.Down,
                _ => context.JumpState
            };
        }

        private void SetGravity(IBehaviourContext context, ref BehaviourFrame frame)
        {
            frame.Motion.Gravity = context.JumpState switch
            {
                (JumpState.Up) => context.KConfig.GravityJumpUp,
                (JumpState.Apex) => context.KConfig.GravityJumpApex,
                (JumpState.Down) => context.KConfig.GravityJumpDown,
                _ => context.KConfig.GravityFall
            };
        }
    }

}