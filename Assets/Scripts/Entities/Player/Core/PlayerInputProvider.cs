using Aetherborn.Core.Constants;
using Aetherborn.Core.Utilities;
using Aetherborn.Core.Input;
using UnityEngine;
using Aetherborn.Entities.Common;
using Aetherborn.Core.Events;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Handles player input
    /// </summary>
    public sealed class PlayerInputProvider : MonoBehaviour, IInputProvider<PlayerInput>
    {
        private IEventBus _inputBus;
        private IEventBus _localEvents;
        
        [SerializeField] private Transform cameraTransform;
        private InputBuffer _inputBuffer;

        private Vector2 _inputDirection;
        private bool _sprinting;
        
        private Impulse _impulse;

        public void Awake()
        {
            _inputBuffer = new InputBuffer();

            _inputBus = InputManager.Bus;
            _localEvents = GetComponent<IEventBus>();
            if (_localEvents == null)
            {
                Debug.LogError($"{name}: no IEventBus");
            }
        }
        
        private void OnEnable()
        {
            _localEvents?.Subscribe<ImpulseAppliedEvent>(this, OnImpulseApplied);

            _inputBus?.Subscribe<MoveInputEvent>(this, OnMoveInput);
            _inputBus?.Subscribe<SprintInputEvent>(this, OnSprintInput);
            _inputBus?.Subscribe<JumpInputEvent>(this, OnJumpInput);
            _inputBus?.Subscribe<DashInputEvent>(this, OnDashInput);
            _inputBus?.Subscribe<AttackInputEvent>(this, OnAttackInput);
            _inputBus?.Subscribe<InteractInputEvent>(this, OnInteractInput);
        }

        private void OnDisable()
        {
            _localEvents?.Unsubscribe<ImpulseAppliedEvent>(OnImpulseApplied);

            _inputBus?.Unsubscribe<MoveInputEvent>(OnMoveInput);
            _inputBus?.Unsubscribe<SprintInputEvent>(OnSprintInput);
            _inputBus?.Unsubscribe<JumpInputEvent>(OnJumpInput);
            _inputBus?.Unsubscribe<DashInputEvent>(OnDashInput);
            _inputBus?.Unsubscribe<AttackInputEvent>(OnAttackInput);
            _inputBus?.Unsubscribe<InteractInputEvent>(OnInteractInput);
        }

        public PlayerInput Collect()
        {
            var input = new PlayerInput
            {
                Impulse = _impulse,
                Buffer = _inputBuffer,
                InputDirection = _inputDirection,
                CameraTransform = cameraTransform,
                Sprinting = _sprinting,
                JumpTrigger = _inputBuffer.IsInputActive(InputTypes.Jump),
                DashTrigger = _inputBuffer.IsInputActive(InputTypes.Dash),
                AttackTrigger = _inputBuffer.IsInputActive(InputTypes.Attack),
                InteractTrigger = _inputBuffer.IsInputActive(InputTypes.Interact),
            };

            _impulse = Impulse.Default;

            return input;
        }
        
        private void OnImpulseApplied(ImpulseAppliedEvent e)
        {
            _impulse = e.Impulse;
        }

        
        private void OnMoveInput(MoveInputEvent e)
        {
            _inputDirection = e.MoveInput;
        }

        private void OnSprintInput(SprintInputEvent e)
        {
            _sprinting = e.IsSprinting;
        }

        private void OnJumpInput(JumpInputEvent e)
        {
            _inputBuffer?.AddInput(InputTypes.Jump);
        }

        private void OnDashInput(DashInputEvent e)
        {
            _inputBuffer?.AddInput(InputTypes.Dash);
        }

        private void OnAttackInput(AttackInputEvent e)
        {
            _inputBuffer?.AddInput(InputTypes.Attack);
        }

        private void OnInteractInput(InteractInputEvent e)
        {
            _inputBuffer?.AddInput(InputTypes.Interact);
        }
    }
}