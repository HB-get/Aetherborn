using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Motion state for when the character is not moving
    /// </summary>
    public class Idle : State<PlayerInput>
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

            ctx.Frame.AnimationIntent.LocomotionSpeed = 0;
        }
    }
}