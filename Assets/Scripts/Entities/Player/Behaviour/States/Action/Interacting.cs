using Aetherborn.Core.Constants;
using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Action state for when the character is interacting with something
    /// </summary>
    public class Interacting : State
    {
        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            
        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            
        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            frame.motion.targetHorizontal = Vector3.zero;
            frame.motion.overrideVelocity = Vector3.zero;
            frame.motion.verticalImpulse = 0;
            context.JumpState = JumpState.None;
            
            frame.animation.locomotionSpeed = 0;
        }
    }
}