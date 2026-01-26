using System;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Data structure to store a transition between two states
    /// </summary>
    public class StateTransition
    {
        public State FromState { get; set; }
        public State ToState { get; set; }
        public Func<IBehaviourContext, PlayerInput, State, bool> Condition { get; set; }
        public int TransitionWeight { get; set; } = 0;
    }
}