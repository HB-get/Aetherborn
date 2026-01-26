using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Controls transitions between states for the state machine
    /// </summary>
    public class TransitionManager
    {
        private List<StateTransition> _transitions = new List<StateTransition>();

        /// <summary>
        /// Create a new transition between two states that will occur when the condition is true
        /// </summary>
        public void AddTransition(State from, State to, 
            Func<IBehaviourContext, PlayerInput, State, bool> condition, int weight = 0)
        {
            _transitions.Add(new StateTransition
            {
                FromState = from,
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
            var current = root;
            State resolved = root;

            while (current != null)
            {
                resolved = current;
                // Check for transitions from the current state
                var applicableTransitions = _transitions
                    .Where(t => t.FromState == current && t.Condition(context, input, current))
                    .OrderByDescending(t => t.TransitionWeight)
                    .ToList();

                if (applicableTransitions.Any())
                {
                    // If there are transitions, return the first one (highest weight)
                    return applicableTransitions.First().ToState;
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