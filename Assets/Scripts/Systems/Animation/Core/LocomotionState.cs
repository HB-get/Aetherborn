using UnityEngine;

namespace Aetherborn.Systems.Animation
{
    /// <summary>
    /// Stores state values for the locomotion layer for character animation controllers
    /// </summary>
    public struct LocomotionState
    {
        public LocomotionType locomotionType;
        public float phase;
        public float speed;
        public bool grounded;
    }
}