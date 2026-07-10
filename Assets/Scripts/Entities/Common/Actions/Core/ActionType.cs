using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Enum for the intent for the player's action
    /// </summary>
    public enum ActionType
    {
        None = 0,
        Attack,
        InteractionRequest,
        Interacting,
    }
}