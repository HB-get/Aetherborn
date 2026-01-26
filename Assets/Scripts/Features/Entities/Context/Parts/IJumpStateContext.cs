using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public interface IJumpStateContext
    {
        JumpStatus JumpStage { get; set; }
    }
}