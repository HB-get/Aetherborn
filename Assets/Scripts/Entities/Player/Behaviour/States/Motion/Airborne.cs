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

            frame.motion.maxDecel = context.KConfig.airBrake;
        }

        private void GetNextJumpState(IBehaviourContext context)
        {
            float verticalSpeed = Vector3.Dot(context.Velocity, context.Up);
            if (context.IsGrounded && context.JumpState != JumpState.Up)
            {
                if (verticalSpeed <= context.KConfig.tolerance)
                {
                    context.JumpState = JumpState.None;
                }
                return;
            }
            
            context.JumpState = context.JumpState switch
            {
                JumpState.Up when Mathf.Abs(verticalSpeed) < context.KConfig.jumpApexYSpeed => JumpState.Apex,
                JumpState.Apex when verticalSpeed < -context.KConfig.jumpApexYSpeed => JumpState.Down,
                _ => context.JumpState
            };
        }

        private void SetGravity(IBehaviourContext context, ref BehaviourFrame frame)
        {
            frame.motion.gravity = context.JumpState switch
            {
                (JumpState.Up) => context.KConfig.gravityJumpUp,
                (JumpState.Apex) => context.KConfig.gravityJumpApex,
                (JumpState.Down) => context.KConfig.gravityJumpDown,
                _ => context.KConfig.gravityFall
            };
        }
    }

}