using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Default action state for when the character is not performing an action
    /// </summary>
    public class NoAction : State<PlayerInput>
    {
        protected override void OnEnter(CharacterContext ctx, PlayerInput input)
        {
            
        }

        protected override void OnExit(CharacterContext ctx, PlayerInput input)
        {

        }

        protected override void OnUpdate(CharacterContext ctx, PlayerInput input)
        {
            
        }
    }
}