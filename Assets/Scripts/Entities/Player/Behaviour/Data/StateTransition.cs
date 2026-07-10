using System;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Data structure to store a transition between two states
    /// </summary>
    public class StateTransition
    {
        public State ToState { get; set; }
        public Func<IBehaviourContext, PlayerInput, State, bool> Condition { get; set; }
        public int TransitionWeight { get; set; } = 0;
    }
}