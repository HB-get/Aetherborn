using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Action state for when the character is attacking
    /// </summary>
    public class Attacking : State<PlayerInput>
    {
        protected override ControlPriority LockedInterruptPriority => ControlPriority.Medium;
        
        protected override void OnEnter(CharacterContext ctx, PlayerInput input)
        {
            
        }

        protected override void OnExit(CharacterContext ctx, PlayerInput input)
        {

        }

        protected override void OnUpdate(CharacterContext ctx, PlayerInput input)
        {
            
        }
    }
}