using Aetherborn.Core.Constants;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Leaf motion state for when the character has initiated a jump
    /// </summary>
    public class StartJump : State<PlayerInput>
    {

        protected override void OnEnter(CharacterContext ctx, PlayerInput input)
        {
            input.Buffer.ConsumeInput(InputTypes.Jump);
        }

        protected override void OnExit(CharacterContext ctx, PlayerInput input)
        {
            ctx.Status.JumpState = JumpState.Up;
            ctx.Frame.MotionIntent.VerticalImpulse = ctx.Config.JumpImpulse;
            
        }

        protected override void OnUpdate(CharacterContext ctx, PlayerInput input)
        {
            
        }
    }
}