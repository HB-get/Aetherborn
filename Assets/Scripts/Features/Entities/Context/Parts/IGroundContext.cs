using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public interface IGroundContext
    {
        bool IsGrounded { get; }
        GroundInfo Ground { get; }
        IMovingPlatform MovingPlatform { get; }
    }
}