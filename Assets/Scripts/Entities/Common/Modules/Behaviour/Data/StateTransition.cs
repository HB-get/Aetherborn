using System;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Data structure to store a transition between two states
    /// </summary>
    public class StateTransition<TInput>
        where TInput : IInput
    {
        public IState<TInput> ToState { get; set; }
        public Func<CharacterContext, TInput, IState<TInput>, bool> Condition { get; set; }
        public int TransitionWeight { get; set; }
    }
}