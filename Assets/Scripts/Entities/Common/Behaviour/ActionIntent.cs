using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// A component of behaviour frames, communicates intent for motion
    /// </summary>
    public struct ActionIntent
    {
        public static ActionIntent Default => new ActionIntent()
        {
            Attack = default,
            Type = default,
        };

        public ActionType Type;

        public IAttack Attack;
        public bool BeginningAttack;
    }
}