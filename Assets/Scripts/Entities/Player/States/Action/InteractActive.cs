using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Action state for when the character is interacting with something
    /// </summary>
    public class InteractActive : State<PlayerInput>
    {
        protected override void OnEnter(CharacterContext ctx, PlayerInput input)
        {
            
        }

        protected override void OnExit(CharacterContext ctx, PlayerInput input)
        {
            
        }

        protected override void OnUpdate(CharacterContext ctx, PlayerInput input)
        {
            ctx.Frame.ActionIntent.Type = ActionType.InteractActive;

            Vector3 toTarget = ctx.Status.InteractTarget.transform.position - ctx.Frame.NextPosition;
            ctx.Frame.MotionIntent.TargetRotation = Vector3.ProjectOnPlane(toTarget, Vector3.up).normalized;
        }
    }
}