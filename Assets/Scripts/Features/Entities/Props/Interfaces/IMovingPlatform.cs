using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// An interface used for platforms that characters can stand on and be moved by
    /// </summary>
    public interface IMovingPlatform
    {
        /// <summary>
        /// Get the movement of the platform to be added to the movement of the character standing on it
        /// </summary>
        public Vector3 GetForcedMovement();
    }
}