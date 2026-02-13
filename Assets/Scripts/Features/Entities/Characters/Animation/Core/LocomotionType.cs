using UnityEngine;

namespace Aetherborn.Features.Animation
{
    /// <summary>
    /// Used by animation controllers to control pose targets depending on the character's locomotion type
    /// </summary>
    public enum LocomotionType
    {
        Idle,
        Walk,
        Air,
    }
}