using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Motion state for when the character is moving
    /// </summary>
    public class Moving : State
    {

        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            frame.motion.targetHorizontal = (
                Vector3.ProjectOnPlane(input.cameraTransform.forward, 
                context.Up).normalized * input.inputDirection.y) +
                (Vector3.ProjectOnPlane(input.cameraTransform.right,
                context.Up).normalized * input.inputDirection.x).normalized;
        }
    }
}