using UnityEngine;
using Aetherborn.Core.Utilities;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Data structure used by the player to communicate from IInputProvider to IBehaviourController
    /// Communicates player intent via keyboard/mouse input, as well as environmental input set externally
    /// </summary>
    public struct PlayerInput : IInput
    {
        public Impulse Impulse { get; set; }
        public InputBuffer Buffer;
        public Vector2 InputDirection;
        public Transform CameraTransform;
        public bool Sprinting;
        public bool JumpTrigger;
        public bool DashTrigger;
        public bool AttackTrigger;
        public bool InteractTrigger;
    }
}