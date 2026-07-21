using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// A hierarchical state machine, used to control player behaviour
    /// </summary>
    public class StateMachine
    {
        public readonly TransitionManager transitionManager;
        private State Root { get; }

        private State CurrentState => _currentStateStack.Count > 0 ? _currentStateStack.Peek() : null;
        private readonly Stack<State> _currentStateStack;
        
        private List<State> _pathStateA = new();
        private List<State> _pathStateB = new();

        /// <summary>
        /// Debug method, returns the path of the current state
        /// </summary>
        public string GetHSMStack()
        {
            return string.Join("/", _currentStateStack.Select(s => s.ToString().Split('.')[^1]));
        }

        public StateMachine(State root, Transform transform)
        {
            transitionManager = new TransitionManager();
            // ReSharper disable once NotResolvedInText
            Root = root ?? throw new ArgumentNullException("Root state cannot be null");
            _currentStateStack = new Stack<State>();
        }

        /// <summary>
        /// Set and enter the initial state
        /// </summary>
        public void Initialize(State startingState)
        {
            // Populate initial state stack and run OnEnter methods
            List<State> pathToStartingState = GetPathToState(startingState);
            foreach (State state in pathToStartingState)
            {
                _currentStateStack.Push(state);
                var frame = new BehaviourFrame();
                state.Enter(null, default, ref frame);
            }
        }

        /// <summary>
        /// Progress the state machine for the current physics frame
        /// Checks for valid transitions then updates current state from root -> leaf
        /// </summary>
        public void Tick(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {   
            // Check for transitions
            State nextState = transitionManager.GetResolvedState(Root, context, input);

            if (nextState != null && nextState != CurrentState && CanTransition(nextState))
            {
                ChangeState(nextState, context, input, ref frame);
            }

            CurrentState.Update(context, input, ref frame);
        }

        /// <summary>
        /// Finds the root down path through the tree to a given state
        /// </summary>
        private List<State> GetPathToState(State targetState)
        {
            List<State> path = new();
            for (State s = targetState; s != Root && s != null; s = s.Parent)
            {
                path.Add(s);
            }
            path.Add(Root);
            path.Reverse();
            
            return path;
        }

        /// <summary>
        /// Checks if a transition to a given state will be valid (based on priority rules).
        /// </summary>
        private bool CanTransition(State newState)
        {
            if (newState != null)
            {
                return newState.InterruptPriority >= CurrentState.InterruptPriority;
            }

            Debug.LogWarning("Cannot transition to null state");
            return false;
        }

        /// <summary>
        /// Changes the current state, running Enter (root -> leaf) and Exit (leaf -> root) methods
        /// </summary>
        private void ChangeState(State newState, IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            State lca = FindCommonAncestor(CurrentState, newState);
            
            if (_currentStateStack.Count < 1)
            {
                Debug.LogError($"Empty state stack.");
                return;
            }

            // OnExit called leaf -> root
            while (_currentStateStack.Peek() != lca)
            {
                State s = _currentStateStack.Pop();
                s.Exit(context, input, ref frame);
                s.ActiveChild = null;
            }

            // Set children from new state up to lca
            for (State s = newState; s != lca; s = s.Parent)
            {
                if (s.Parent == null)
                {
                    Debug.LogError($"State {s} has no parent but is not the root during transition");
                    return;
                }
                s.Parent.ActiveChild = s;
            }

            // Set default children from new state down to leaf
            for (State s = newState; s != null; s = s.ActiveChild)
            {
                s.ActiveChild = s.DefaultChild;
            }

            // OnEnter called root -> leaf
            for (State s = lca.ActiveChild; s != null; s = s.ActiveChild)
            {
                s.Enter(context, input, ref frame);
                _currentStateStack.Push(s);
            }
        }

        /// <summary>
        /// Finds the lowest state in the hierarchy that is the parent of two given states
        /// </summary>
        private State FindCommonAncestor(State a, State b)
        {
            _pathStateA = GetPathToState(a);
            _pathStateB = GetPathToState(b);

            State commonAncestor = Root;
            int minLength = Math.Min(_pathStateA.Count, _pathStateB.Count);

            for (int i = 0; i < minLength; i++)
            {
                if (_pathStateA[i] == _pathStateB[i])
                {
                    commonAncestor = _pathStateA[i];
                }
                else
                {
                    break;
                }
            }

            return commonAncestor;
        }
    }

}