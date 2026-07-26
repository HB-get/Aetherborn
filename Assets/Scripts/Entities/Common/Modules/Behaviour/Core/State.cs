namespace Aetherborn.Entities.Common
{
    public abstract class State<TInput> : IState<TInput>
        where TInput : IInput
    {
        public bool RequestExit { get; protected set; }
        
        public IState<TInput> Parent { get; private set; }
        public IState<TInput> DefaultChild { get; private set; }
        public IState<TInput> ActiveChild { get; set; }

        /// <summary>
        /// Configure state with its place in the hierarchy
        /// </summary>
        public void Configure(State<TInput> parent, State<TInput> defaultChild)
        {
            Parent = parent;
            DefaultChild = defaultChild;
        }

        /// <summary>
        /// Publically accessible Enter method for logic that applies to all states
        /// </summary>
        public void Enter(CharacterContext ctx, TInput input)
        {
            OnEnter(ctx, input);
        }

        /// <summary>
        /// Publically accessible Exit method for logic that applies to all states
        /// </summary>
        public void Exit(CharacterContext ctx, TInput input)
        {
            UnlockState();
            RequestExit = false;

            OnExit(ctx, input);
        }


        /// <summary>
        /// Publically accessible Update method for logic that applies to all states
        /// Runs the Update methods of parents from root -> leaf
        /// </summary>
        public void Update(CharacterContext ctx, TInput input)
        {
            Parent?.Update(ctx, input);

            OnUpdate(ctx, input);
        }
        
        /// <summary>
        /// internal Enter method for logic to run when this state is entered
        /// </summary>
        protected abstract void OnEnter(CharacterContext ctx, TInput input);
        
        /// <summary>
        /// internal Exit method for logic to run when this state is exited
        /// </summary>
        protected abstract void OnExit(CharacterContext ctx, TInput input);
        
        /// <summary>
        /// internal Update method for logic to run when this state is updated
        /// </summary>
        protected abstract void OnUpdate(CharacterContext ctx, TInput input);

        // Locking
        protected virtual ControlPriority LockedInterruptPriority => ControlPriority.None;
        protected virtual ControlPriority DefaultInterruptPriority => ControlPriority.None;
        private bool IsLocked { get; set; }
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