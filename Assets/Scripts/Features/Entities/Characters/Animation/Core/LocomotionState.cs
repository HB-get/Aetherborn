using UnityEngine;

namespace Aetherborn.Features.Animation
{
    /// <summary>
    /// Stores state values for the locomotion layer for character animation controllers
    /// </summary>
    public struct LocomotionState
    {
        public LocomotionType LocomotionType;
        public float Phase;
        public float Speed;
        public bool Grounded;
    }
}