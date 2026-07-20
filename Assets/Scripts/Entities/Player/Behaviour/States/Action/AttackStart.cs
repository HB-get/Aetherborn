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
            frame.action.type = ActionType.AttackStart;

            frame.action.attack = AttackKey.PlayerNormalAttack1; // This should depend on input and other circumstances

            RequestExit = true;
        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            
        }
    }
}