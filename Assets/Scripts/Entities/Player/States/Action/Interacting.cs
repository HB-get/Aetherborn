using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Action state for when the character is interacting with something
    /// </summary>
    public class Interacting : State<PlayerInput>
    {
        protected override void OnEnter(CharacterContext ctx, PlayerInput input)
        {
            
        }

        protected override void OnExit(CharacterContext ctx, PlayerInput input)
        {
            
        }

        protected override void OnUpdate(CharacterContext ctx, PlayerInput input)
        {
            ctx.Frame.MotionIntent.TargetHorizontal = Vector3.zero;
            ctx.Frame.MotionIntent.OverrideVelocity = Vector3.zero;
            ctx.Frame.MotionIntent.VerticalImpulse = 0;
            ctx.Status.JumpState = JumpState.None;
            
            ctx.Frame.AnimationIntent.LocomotionSpeed = 0;
        }
    }
}