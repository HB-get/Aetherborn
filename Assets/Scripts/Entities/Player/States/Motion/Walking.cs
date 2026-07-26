using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Leaf motion state when the character is walking slowly
    /// </summary>
    public class Walking : State<PlayerInput>
    {

        protected override void OnEnter(CharacterContext ctx, PlayerInput input)
        {

        }

        protected override void OnExit(CharacterContext ctx, PlayerInput input)
        {

        }

        protected override void OnUpdate(CharacterContext ctx, PlayerInput input)
        {
            ctx.Frame.MotionIntent.TargetHorizontal *= ctx.Config.maxWalkSpeed;
            ctx.Frame.MotionIntent.MaxAccel = ctx.Config.walkAccel;

            ctx.Frame.AnimationIntent.LocomotionSpeed = ctx.Config.maxWalkSpeed;
        }
    }
}