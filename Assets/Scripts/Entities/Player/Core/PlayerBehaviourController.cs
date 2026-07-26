using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    public class PlayerBehaviourController : BehaviourController<PlayerInput>
    {
        public PlayerBehaviourController(
            StateMachine<PlayerInput> reaction, 
            StateMachine<PlayerInput> motion, 
            StateMachine<PlayerInput> action
            ) : base(reaction, motion, action) { }
    }
}