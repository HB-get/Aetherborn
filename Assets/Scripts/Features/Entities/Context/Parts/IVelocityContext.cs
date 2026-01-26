using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public interface IVelocityContext
    {
        Vector3 Velocity { get; }
        Vector3 FrameVelocity { get; }
        Vector3 HVelocity { get; }
        Vector3 VVelocity { get; }
    }
}