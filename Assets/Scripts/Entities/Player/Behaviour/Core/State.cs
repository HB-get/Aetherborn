using System;
using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    public abstract class State : IControlNode
    {
        protected StateMachine Machine;
        public State Parent { get; private set; }
        public State DefaultChild { get; set; }
        public State ActiveChild { get; set; }
        public bool RequestExit { get; protected set; }

        protected bool EnteredThisFrame = false;

        /// <summary>
        /// Configure state with its place in the hierarchy
        /// </summary>
        public void Configure(StateMachine sm, State parent, State defaultChild = null)
        {
            if (sm == null)
            {
                throw new ArgumentNullException(nameof(sm), "StateMachine cannot be null");
            }

            Machine = sm;
            Parent = parent;
            DefaultChild = defaultChild;
        }

        /// <summary>
        /// Publically accessible Enter method for logic that applies to all states
        /// </summary>
        public void Enter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            OnEnter(context, input, ref frame);
            EnteredThisFrame = true;
            WindupTimer = 0f;
            RecoverTimer = 0f;
        }

        /// <summary>
        /// Publically accessible Exit method for logic that applies to all states
        /// </summary>
        public void Exit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            UnlockState();
            RequestExit = false;

            OnExit(context, input, ref frame);
        }


        /// <summary>
        /// Publically accessible Update method for logic that applies to all states
        /// Runs the Update methods of parents from root -> leaf
        /// </summary>
        public void Update(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            if (Parent != null)
            {
                Parent.Update(context, input, ref frame);
            }

            OnUpdate(context, input, ref frame);
            
            EnteredThisFrame = false;
        }
        /// <summary>
        /// internal Enter method for logic to run when this state is entered
        /// </summary>
        protected abstract void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame);
        /// <summary>
        /// internal Exit method for logic to run when this state is exited
        /// </summary>
        protected abstract void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame);
        /// <summary>
        /// internal Update method for logic to run when this state is updated
        /// </summary>
        protected abstract void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame);

        protected float WindupTimer;
        protected float RecoverTimer;
        protected virtual bool Windup()
        {
            return true;
        }
        protected virtual bool Recover()
        {
            return true;
        }

        protected virtual ControlPriority LockedInterruptPriority { get; } = ControlPriority.None;
        protected virtual ControlPriority DefaultInterruptPriority { get; } = ControlPriority.None;
        public bool IsLocked { get; private set; }
        public ControlPriority InterruptPriority => IsLocked ? LockedInterruptPriority : DefaultInterruptPriority;

        protected virtual void LockState()
        {
            IsLocked = true;
        }

        protected virtual void UnlockState()
        {
            IsLocked = false;
        }
    }
}