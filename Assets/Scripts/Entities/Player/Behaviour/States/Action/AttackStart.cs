using Aetherborn.Core.Constants;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Leaf action state for when the character is executing a normal attack
    /// </summary>
    public class AttackStart : State
    {
        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            input.buffer.ConsumeInput(InputTypes.Attack);
            
            frame.action.type = ActionType.AttackStart;

            // This should depend on input and other circumstances
            // If attack is not possible just don't set it and it'll exist automatically
            frame.action.attack = AttackKey.PlayerNormalAttack1;
        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            
        }
    }
}