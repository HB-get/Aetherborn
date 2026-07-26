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

            _localEvents = GetComponent<EntityEventBus>();
            _inputBus = InputManager.Bus;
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
                buffer = _inputBuffer,
                inputDirection = _inputDirection,
                cameraTransform = cameraTransform,
                sprinting = _sprinting,
                jumpTrigger = _inputBuffer.IsInputActive(InputTypes.Jump),
                dashTrigger = _inputBuffer.IsInputActive(InputTypes.Dash),
                attackTrigger = _inputBuffer.IsInputActive(InputTypes.Attack),
                interactTrigger = _inputBuffer.IsInputActive(InputTypes.Interact),
            };

            _impulse = Impulse.Default;

            return input;
        }
        
        private void OnImpulseApplied(ImpulseAppliedEvent e)
        {
            _impulse = e.impulse;
        }

        
        private void OnMoveInput(MoveInputEvent e)
        {
            _inputDirection = e.moveInput;
        }

        private void OnSprintInput(SprintInputEvent e)
        {
            _sprinting = e.isSprinting;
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