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
        // From IInput
        public Impulse Impulse { get; set; }
        
        // Specific to Player
        public InputBuffer Buffer { get; set; }
        public Vector2 InputDirection { get; set; }
        public Transform CameraTransform { get; set; }
        public bool Sprinting { get; set; }
        public bool JumpTrigger { get; set; }
        public bool DashTrigger { get; set; }
        public bool AttackTrigger { get; set; }
        public bool InteractTrigger { get; set; }
    }
}