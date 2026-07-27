using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Leaf motion state for when the character is in the air and moving
    /// </summary>
    public class AirMoving : State<PlayerInput>
    {

        protected override void OnEnter(CharacterContext ctx, PlayerInput input)
        {

        }

        protected override void OnExit(CharacterContext ctx, PlayerInput input)
        {

        }

        protected override void OnUpdate(CharacterContext ctx, PlayerInput input)
        {
            ctx.Frame.MotionIntent.TargetHorizontal = (
                Vector3.ProjectOnPlane(input.CameraTransform.forward,
                Vector3.up).normalized * input.InputDirection.y +
                Vector3.ProjectOnPlane(input.CameraTransform.right,
                    Vector3.up).normalized * input.InputDirection.x).normalized * ctx.Config.MaxAirSpeed;
            ctx.Frame.MotionIntent.MaxAccel = ctx.Config.AirAccel;
        }
    }
}