namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Implementation of BehaviourController used by the player
    /// Contains three sequential hiearchical state machines
    /// </summary>
    public class BehaviourController<TInput> : IBehaviourController<TInput>
        where TInput : IInput
    {
        private readonly StateMachine<TInput> _motion;
        private readonly StateMachine<TInput> _action;
        private readonly StateMachine<TInput> _reaction;

        public BehaviourController(StateMachine<TInput> reaction, StateMachine<TInput> motion, StateMachine<TInput> action)
        {
            _motion = motion;
            _action = action;
            _reaction = reaction;
        }

        public void Tick(CharacterContext ctx, TInput input)
        {
            _motion.Tick(ctx, input);
            _action.Tick(ctx, input);
            _reaction.Tick(ctx, input);
        }

        public string[] GetStateStacks()
        {
            return new []
            {
                _motion.GetHSMStack(),
                _action.GetHSMStack(),
                _reaction.GetHSMStack(),
            };
        }
    }
}