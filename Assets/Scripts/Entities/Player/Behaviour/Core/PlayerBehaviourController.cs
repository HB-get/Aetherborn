using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Implementation of BehaviourController used by the player
    /// Contains three sequential hiearchical state machines
    /// </summary>
    public class PlayerBehaviourController : IBehaviourController<PlayerInput>
    {
        private readonly StateMachine _reaction;
        private readonly StateMachine _motion;
        private readonly StateMachine _action;

        public PlayerBehaviourController(StateMachine reaction, StateMachine motion, StateMachine action)
        {
            _reaction = reaction;
            _motion = motion;
            _action = action;
        }

        public BehaviourFrame Tick(IBehaviourContext context, PlayerInput input)
        {
            var frame = BehaviourFrame.Default;

            _reaction.Tick(context, input, ref frame);
            _motion.Tick(context, input, ref frame);
            _action.Tick(context, input, ref frame);

            return frame;
        }
    }
}