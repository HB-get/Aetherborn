using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// A component of behaviour frames, communicates intent for motion
    /// </summary>
    public struct ActionIntent
    {
        public static ActionIntent Default => new ActionIntent()
        {
            Attack = default,
            Type = PlayerActionType.None,
        };

        public PlayerActionType Type;

        public IAttack Attack;
        public bool BeginningAttack;
    }
}