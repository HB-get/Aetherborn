using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Implementation of BehaviourController used by the player
    /// Contains three sequential hiearchical state machines
    /// </summary>
    public class PlayerBehaviourController : IBehaviourController<PlayerInput>
    {
        private readonly StateMachine _motion;
        private readonly StateMachine _action;
        private readonly StateMachine _reaction;

        public PlayerBehaviourController(StateMachine reaction, StateMachine motion, StateMachine action)
        {
            _motion = motion;
            _action = action;
            _reaction = reaction;
        }

        public BehaviourFrame Tick(IBehaviourContext context, PlayerInput input)
        {
            var frame = BehaviourFrame.Default;

            _motion.Tick(context, input, ref frame);
            _action.Tick(context, input, ref frame);
            _reaction.Tick(context, input, ref frame);

            return frame;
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