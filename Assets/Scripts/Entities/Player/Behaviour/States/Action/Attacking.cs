using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Action state for when the character is attacking
    /// </summary>
    public class Attacking : State
    {
        protected override ControlPriority LockedInterruptPriority { get; } = ControlPriority.Medium;
        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            frame.Action.BeginningAttack = true;
            LockState();
        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            frame.Action.Type = ActionType.Attack;
        }
    }
}