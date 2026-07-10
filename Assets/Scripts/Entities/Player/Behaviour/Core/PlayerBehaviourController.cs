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
        public StateMachine Reaction;
        public StateMachine Motion;
        public StateMachine Action;

        public PlayerBehaviourController(StateMachine reaction, StateMachine motion, StateMachine action)
        {
            Reaction = reaction;
            Motion = motion;
            Action = action;
        }

        public BehaviourFrame Tick(IBehaviourContext context, PlayerInput input)
        {
            var frame = BehaviourFrame.Default;

            Reaction.Tick(context, input, ref frame);
            Motion.Tick(context, input, ref frame);
            Action.Tick(context, input, ref frame);

            return frame;
        }
    }
}