using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public interface IJumpStateContext
    {
        JumpState JumpState { get; set; }
    }
}