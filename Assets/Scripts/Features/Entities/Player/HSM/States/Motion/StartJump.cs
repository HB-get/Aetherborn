using Aetherborn.Core.Constants;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Leaf motion state for when the character has initiated a jump
    /// </summary>
    public class StartJump : State
    {

        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            input.Buffer?.ConsumeInput(InputNames.Jump);
        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            context.JumpStage = JumpStatus.Up;
            frame.Motion.VerticalImpulse = context.CConfig.JumpImpulse;
            
        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            
        }
    }
}