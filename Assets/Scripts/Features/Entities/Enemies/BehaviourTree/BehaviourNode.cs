namespace Aetherborn.Features.Entities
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