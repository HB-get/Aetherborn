using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Leaf motion state for when the character is sprinting fast (sprint button held)
    /// </summary>
    public class Sprinting : State<PlayerInput>
    {

        protected override void OnEnter(CharacterContext ctx, PlayerInput input)
        {

        }

        protected override void OnExit(CharacterContext ctx, PlayerInput input)
        {

        }

        protected override void OnUpdate(CharacterContext ctx, PlayerInput input)
        {
            ctx.Frame.MotionIntent.TargetHorizontal *= ctx.Config.maxSprintSpeed;
            ctx.Frame.MotionIntent.MaxAccel = ctx.Config.sprintAccel;

            ctx.Frame.AnimationIntent.LocomotionSpeed = ctx.Config.maxSprintSpeed;
        }
    }
}