using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Enemies
{
    /// <summary>
    /// Critter-specific entity controller. Replaces CritterInstaller.
    /// </summary>
    public class CritterController : CharacterController<EnemyInput>
    {
        protected override IBehaviourController<EnemyInput> BuildBehaviour(CharacterContext ctx)
        {
            return new BehaviourController<EnemyInput>(null, null, null);
        }
        
        protected override IKinematicsController BuildKinematics()
        {
            return new CharacterKinematics();
        }
    }
}