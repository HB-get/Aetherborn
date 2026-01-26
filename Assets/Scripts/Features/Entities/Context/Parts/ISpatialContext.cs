using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public interface ISpatialContext
    {
        Vector3 NextPosition { get; }
        Quaternion NextRotation { get; }
        Vector3 StartPosition { get; }
        Quaternion StartRotation { get; }
        Vector3 Up { get; }
        Vector3 Forward { get; }
    }
}