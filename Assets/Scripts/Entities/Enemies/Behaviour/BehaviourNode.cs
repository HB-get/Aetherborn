using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Enemies
{
    /// <summary>
    /// BehaviourController used by enemies and npcs
    /// </summary>
    public class BehaviourNode : IBehaviourController<EnemyInput>
    {
        public BehaviourFrame Tick(IBehaviourContext context, EnemyInput action)
        {
            return new BehaviourFrame();
        }
    }
}