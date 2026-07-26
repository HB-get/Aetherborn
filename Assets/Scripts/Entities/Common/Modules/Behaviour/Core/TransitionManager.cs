using System;
using System.Collections.Generic;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Controls transitions between states for the state machine
    /// </summary>
    public class TransitionManager<TInput>
        where TInput : IInput
    {
        private readonly Dictionary<IState<TInput>, List<StateTransition<TInput>>> _transitions = new();

        /// <summary>
        /// Create a new transition between two states that will occur when the condition is true
        /// </summary>
        public void AddTransition(IState<TInput> from, IState<TInput> to, 
            Func<CharacterContext, TInput, IState<TInput>, bool> condition, int weight = 0)
        {
            if (!_transitions.ContainsKey(from))
            {
                _transitions.Add(from, new List<StateTransition<TInput>>());
            }

            _transitions[from].Add(new StateTransition<TInput>
            {
                ToState = to,
                Condition = condition,
                TransitionWeight = weight,
            });
        }

        /// <summary>
        /// Find the deepest applicable state in the hierarchy to be transitioned to
        /// </summary>
        public IState<TInput> GetResolvedState(IState<TInput> root, TInput input, CharacterContext ctx)
        {
            IState<TInput> current = root;
            IState<TInput> resolved = root;

            while (current != null)
            {
                resolved = current;
                // Check for transitions from the current state
                if (_transitions.TryGetValue(current, out List<StateTransition<TInput>> possibleTransitions))
                {
                    IState<TInput> bestState = null;
                    int bestWeight = 0;

                    foreach (StateTransition<TInput> transition in possibleTransitions)
                    {
                        if (!transition.Condition(ctx, input, current)
                            || (transition.TransitionWeight <= bestWeight && bestWeight != 0))
                        {
                            continue;
                        }

                        bestState = transition.ToState;
                        bestWeight = transition.TransitionWeight;
                    }

                    if (bestState != null)
                    {
                        // If there are transitions, return the highest weight one
                        resolved = bestState;
                        current = bestState;
                    }
                }

                // If no transitions, try to go deeper in the hierarchy
                if (current.ActiveChild != null)
                {
                    current = current.ActiveChild;
                }
                else if (current.DefaultChild != null)
                {
                    current = current.DefaultChild;
                }
                else
                {
                    // No more children to explore
                    break;
                }
            }

            return resolved;
        }
    }
}