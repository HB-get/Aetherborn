using System;
using System.Collections.Generic;
using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Controls transitions between states for the state machine
    /// </summary>
    public class TransitionManager
    {
        private readonly Dictionary<State, List<StateTransition>> _transitions = new();

        /// <summary>
        /// Create a new transition between two states that will occur when the condition is true
        /// </summary>
        public void AddTransition(State from, State to, 
            Func<IBehaviourContext, PlayerInput, State, bool> condition, int weight = 0)
        {
            if (!_transitions.ContainsKey(from))
            {
                _transitions.Add(from, new List<StateTransition>());
            }

            _transitions[from].Add(new StateTransition
            {
                ToState = to,
                Condition = condition,
                TransitionWeight = weight
            });
        }

        /// <summary>
        /// Find the deepest applicable state in the hierarchy to be transitioned to
        /// </summary>
        public State GetResolvedState(State root, IBehaviourContext context, PlayerInput input)
        {
            State current = root;
            State resolved = root;

            while (current != null)
            {
                resolved = current;
                // Check for transitions from the current state
                if (_transitions.TryGetValue(current, out List<StateTransition> possibleTransitions))
                {
                    State bestState = null;
                    int bestWeight = 0;

                    foreach (StateTransition transition in possibleTransitions)
                    {
                        if (!transition.Condition(context, input, current)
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
                        return bestState;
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