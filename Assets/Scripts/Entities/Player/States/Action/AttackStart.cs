using Aetherborn.Core.Constants;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Leaf action state for when the character is executing a normal attack
    /// </summary>
    public class AttackStart : State<PlayerInput>
    {
        protected override void OnEnter(CharacterContext ctx, PlayerInput input)
        {
            input.Buffer.ConsumeInput(InputTypes.Attack);
            
            ctx.Frame.ActionIntent.Type = ActionType.AttackStart;

            // This should depend on input and other circumstances
            // If attack is not possible just don't set it and it'll exist automatically
            ctx.Frame.ActionIntent.Attack = AttackKey.PlayerNormalAttack1;

            RequestExit = true;
        }

        protected override void OnExit(CharacterContext ctx, PlayerInput input)
        {

        }

        protected override void OnUpdate(CharacterContext ctx, PlayerInput input)
        {
            
        }
    }
}