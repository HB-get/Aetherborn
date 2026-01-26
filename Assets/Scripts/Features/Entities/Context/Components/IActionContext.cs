using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public interface IActionContext :
        ISpatialContext,
        ICollisionContext,
        ICharacterConfigContext,
        IInteractStateContext
    {
        new InteractStatus InteractStatus { get; set; }
        new GameObject InteractCandidate { get; set; }
        new GameObject InteractTarget { get; set; }
    }

}