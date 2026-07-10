using UnityEngine;

namespace Aetherborn.Entities.Common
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