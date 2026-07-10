using System.Collections.Generic;
using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Default action state for when the character is not performing an action
    /// </summary>
    public class NoAction : State
    {
        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            EnteredThisFrame = true;
        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            if (input.InteractTrigger && !EnteredThisFrame)
            {
                frame.Action.Type = ActionType.InteractionRequest;
            }
        }
    }
}