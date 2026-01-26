using Aetherborn.Core.Constants;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Action state for when the character is interacting with something
    /// </summary>
    public class Interact : State
    {
        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            input.Buffer.ConsumeInput(InputNames.Interact);
        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            context.InteractStatus = InteractStatus.Inactive;
            context.InteractTarget = null;
            input.Buffer.ConsumeInput(InputNames.Interact);
        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            frame.Motion.TargetHorizontal = Vector3.zero;
            frame.Motion.OverrideVelocity = Vector3.zero;
            frame.Motion.VerticalImpulse = 0;
            context.JumpStage = JumpStatus.None;

            if (input.InteractTrigger && !EnteredThisFrame)
            {
                RequestExit = true;
                return;
            }

            frame.Action.Type = PlayerActionType.Interacting;

            var toTarget = context.InteractTarget.transform.position - context.NextPosition;
            frame.Motion.TargetRotation = Vector3.ProjectOnPlane(toTarget, context.Up).normalized;
        }
    }
}