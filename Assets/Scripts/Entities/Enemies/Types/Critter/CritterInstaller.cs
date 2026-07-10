using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Enemies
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