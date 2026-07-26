using Aetherborn.Core.Constants;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Action state for when the character is interacting with something
    /// </summary>
    public class InteractStart : State<PlayerInput>
    {
        protected override void OnEnter(CharacterContext ctx, PlayerInput input)
        {
            input.buffer.ConsumeInput(InputTypes.Interact);
            
            ctx.Frame.ActionIntent.Type = ActionType.InteractAttempt;
        }

        protected override void OnExit(CharacterContext ctx, PlayerInput input)
        {
            
        }

        protected override void OnUpdate(CharacterContext ctx, PlayerInput input)
        {
            
        }
    }
}