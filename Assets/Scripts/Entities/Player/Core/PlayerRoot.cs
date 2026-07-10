using System;
using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Implementation of CharacterRoot used for the player
    /// </summary>
    public sealed class PlayerRoot : CharacterRoot<PlayerInput>
    {

        // Dev code
#if UNITY_EDITOR
        [SerializeField] public string Motion = "";
        [SerializeField] public string Action = "";
        [SerializeField] public string Reaction = "";

        private void LateUpdate()
        {
            Motion = ((PlayerBehaviourController)BehaviourController).Motion.GetHSMStack();
            Action = ((PlayerBehaviourController)BehaviourController).Action.GetHSMStack();
            Reaction = ((PlayerBehaviourController)BehaviourController).Reaction.GetHSMStack();
        }
    }
#endif
}
