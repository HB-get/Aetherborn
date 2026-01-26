using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public interface IBehaviourContext :
        ISpatialContext,
        IVelocityContext,
        IGroundContext,
        ICharacterConfigContext,
        IKinematicsConfigContext,
        IJumpStateContext,
        IInteractStateContext
    {
        new InteractStatus InteractStatus { get; set; }
        new GameObject InteractTarget { get; set; }
    }
    
}