using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Initialize the Critter enemy type
    /// </summary>
    [RequireComponent(typeof(EnemyRoot))]
    public sealed class CritterInstaller : EnemyInstaller<CritterPoses>
    {
        protected override void InitializeComponents()
        {
            Animation = new CritterAnimation(Animator, Poses);
            Actions = null;
        }

        protected override IBehaviourController<EnemyInput> SetupController()
        {
            var bt = new BehaviourNode();

            return bt;
        }
    }
}