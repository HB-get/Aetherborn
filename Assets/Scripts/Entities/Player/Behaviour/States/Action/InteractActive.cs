using Aetherborn.Core.Constants;
using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Action state for when the character is interacting with something
    /// </summary>
    public class InteractActive : State
    {
        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            Debug.Log("active interact");
        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            
        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            frame.action.type = ActionType.InteractActive;

            Vector3 toTarget = context.InteractTarget.transform.position - context.NextPosition;
            frame.motion.targetRotation = Vector3.ProjectOnPlane(toTarget, context.Up).normalized;
        }
    }
}