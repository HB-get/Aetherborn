using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// A hierarchical state machine, used to control player behaviour
    /// </summary>
    public class StateMachine<TInput> where TInput : IInput
    {
        public readonly TransitionManager<TInput> transitionManager;
        private IState<TInput> Root { get; }

        private IState<TInput> CurrentState => _currentStateStack.Count > 0 ? _currentStateStack.Peek() : null;
        private readonly Stack<IState<TInput>> _currentStateStack;
        
        private readonly List<IState<TInput>> _pathStateA = new();
        private readonly List<IState<TInput>> _pathStateB = new();

        /// <summary>
        /// Debug method, returns the path of the current state
        /// </summary>
        public string GetHSMStack()
        {
            return string.Join("/", _currentStateStack.Select(s => s.ToString().Split('.')[^1]));
        }

        public StateMachine(IState<TInput> root)
        {
            transitionManager = new TransitionManager<TInput>();
            // ReSharper disable once NotResolvedInText
            Root = root ?? throw new ArgumentNullException("Root state cannot be null");
            _currentStateStack = new Stack<IState<TInput>>();
        }

        /// <summary>
        /// Set and enter the initial state
        /// </summary>
        public void Initialize(CharacterContext ctx, TInput input, IState<TInput> startingState)
        {
            // Populate initial state stack and run OnEnter methods
            GetPathToState(_pathStateA, startingState);
            foreach (IState<TInput> state in _pathStateA)
            {
                _currentStateStack.Push(state);
                state.Enter(ctx, input);
            }
        }

        /// <summary>
        /// Progress the state machine for the current physics frame
        /// Checks for valid transitions then updates current state from root -> leaf
        /// </summary>
        public void Tick(CharacterContext ctx, TInput input)
        {   
            // Check for transitions
            IState<TInput> nextState = transitionManager.GetResolvedState(Root, input, ctx);

            if (nextState != null && nextState != CurrentState && CanTransition(nextState))
            {
                ChangeState(nextState, ctx, input);
            }

            CurrentState.Update(ctx, input);
        }

        /// <summary>
        /// Finds the root down path through the tree to a given state
        /// </summary>
        private void GetPathToState(List<IState<TInput>> path, IState<TInput> targetState)
        {
            path.Clear();
            for (IState<TInput> s = targetState; s != Root && s != null; s = s.Parent)
            {
                path.Add(s);
            }
            path.Add(Root);
            path.Reverse();
        }

        /// <summary>
        /// Checks if a transition to a given state will be valid (based on priority rules).
        /// </summary>
        private bool CanTransition(IState<TInput> newState)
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
        private void ChangeState(IState<TInput> newState, CharacterContext ctx, TInput input)
        {
            IState<TInput> lca = FindCommonAncestor(CurrentState, newState);
            
            if (_currentStateStack.Count < 1)
            {
                Debug.LogError("Empty state stack.");
                return;
            }

            // OnExit called leaf -> root
            while (_currentStateStack.Peek() != lca)
            {
                IState<TInput> s = _currentStateStack.Pop();
                s.Exit(ctx, input);
                s.ActiveChild = null;
            }

            // Set children from new state up to lca
            for (IState<TInput> s = newState; s != lca; s = s.Parent)
            {
                if (s.Parent == null)
                {
                    Debug.LogError($"State {s} has no parent but is not the root during transition");
                    return;
                }
                s.Parent.ActiveChild = s;
            }

            // Set default children from new state down to leaf
            for (IState<TInput> s = newState; s != null; s = s.ActiveChild)
            {
                s.ActiveChild = s.DefaultChild;
            }

            // OnEnter called root -> leaf
            for (IState<TInput> s = lca.ActiveChild; s != null; s = s.ActiveChild)
            {
                s.Enter(ctx, input);
                _currentStateStack.Push(s);
            }
        }

        /// <summary>
        /// Finds the lowest state in the hierarchy that is the parent of two given states
        /// </summary>
        private IState<TInput> FindCommonAncestor(IState<TInput> a, IState<TInput> b)
        {
            GetPathToState(_pathStateA, a);
            GetPathToState(_pathStateB, b);

            IState<TInput> commonAncestor = Root;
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