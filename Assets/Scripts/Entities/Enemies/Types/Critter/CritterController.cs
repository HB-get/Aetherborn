using Aetherborn.Entities.Common;
using UnityEngine;

namespace Aetherborn.Entities.Enemies
{
    /// <summary>
    /// Critter-specific entity controller. Replaces CritterInstaller.
    /// </summary>
    public class CritterController : CharacterController<EnemyInput, CritterPoses>
    {
        protected override void BuildAnimation()
        {
            AnimationController = new CritterAnimation(animator, poses);
        }
        
        protected override IBehaviourController<EnemyInput> BuildBehaviour()
        {
            return new BehaviourNode();
        }
    }
}