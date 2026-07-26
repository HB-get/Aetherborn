using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Default reaction state when no reaction is occurring
    /// </summary>
    public class NoReaction : State<PlayerInput>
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