namespace Aetherborn.Entities.Common
{
    public interface IState<TInput> where TInput : IInput
    {
        public IState<TInput> Parent { get; }
        public IState<TInput> DefaultChild { get; }
        public IState<TInput> ActiveChild { get; set; }
        public bool RequestExit { get; }

        /// <summary>
        /// Configure state with its place in the hierarchy
        /// </summary>
        void Configure(State<TInput> parent, State<TInput> defaultChild);

        /// <summary>
        /// Publically accessible Enter method for logic that applies to all states
        /// </summary>
        void Enter(CharacterContext ctx, TInput input);

        /// <summary>
        /// Publically accessible Exit method for logic that applies to all states
        /// </summary>
        void Exit(CharacterContext ctx, TInput input);

        /// <summary>
        /// Publically accessible Update method for logic that applies to all states
        /// Runs the Update methods of parents from root -> leaf
        /// </summary>
        void Update(CharacterContext ctx, TInput input);
        
        public ControlPriority InterruptPriority { get; }
    }
}