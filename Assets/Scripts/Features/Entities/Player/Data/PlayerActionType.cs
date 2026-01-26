using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Enum for the intent for the player's action
    /// </summary>
    public enum PlayerActionType
    {
        None,
        Attack,
        InteractionRequest,
        Interacting,
    }
}