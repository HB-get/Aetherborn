using Aetherborn.Core.Constants;
using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Action state for when the character is interacting with something
    /// </summary>
    public class Interact : State
    {
        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            input.buffer.ConsumeInput(InputTypes.Interact);
        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            context.InteractStatus = InteractStatus.Inactive;
            context.InteractTarget = null;
            input.buffer.ConsumeInput(InputTypes.Interact);
        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            frame.motion.targetHorizontal = Vector3.zero;
            frame.motion.overrideVelocity = Vector3.zero;
            frame.motion.verticalImpulse = 0;
            context.JumpState = JumpState.None;

            if (input.interactTrigger && !enteredThisFrame)
            {
                RequestExit = true;
                return;
            }

            frame.action.type = ActionType.Interacting;

            Vector3 toTarget = context.InteractTarget.transform.position - context.NextPosition;
            frame.motion.targetRotation = Vector3.ProjectOnPlane(toTarget, context.Up).normalized;
        }
    }
}