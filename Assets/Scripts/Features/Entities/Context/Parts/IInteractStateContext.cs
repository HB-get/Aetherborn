using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public interface IInteractStateContext
    {
        InteractStatus InteractStatus { get; }
        GameObject InteractCandidate { get; }
        GameObject InteractTarget { get; }
    }
}