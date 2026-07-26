using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Motion state for when the character is moving
    /// </summary>
    public class Moving : State<PlayerInput>
    {

        protected override void OnEnter(CharacterContext ctx, PlayerInput input)
        {

        }

        protected override void OnExit(CharacterContext ctx, PlayerInput input)
        {

        }

        protected override void OnUpdate(CharacterContext ctx, PlayerInput input)
        {
            ctx.Frame.MotionIntent.TargetHorizontal = 
                Vector3.ProjectOnPlane(input.cameraTransform.forward, 
                    Vector3.up).normalized * input.inputDirection.y +
                (Vector3.ProjectOnPlane(input.cameraTransform.right,
                    Vector3.up).normalized * input.inputDirection.x).normalized;
        }
    }
}