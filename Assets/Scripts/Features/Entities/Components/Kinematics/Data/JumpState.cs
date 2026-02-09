using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Enum for the character's current jump stage
    /// </summary>
    public enum JumpState
    {
        None,
        Start,
        Up,
        Apex,
        Down,
        Land
    }
}