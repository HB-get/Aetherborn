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
        private IEventBus _globalEvents;
        private IEventBus _localEvents;
        
        [SerializeField] private Transform cameraTransform;
        private InputBuffer _inputBuffer;

        private Vector2 _inputDirection;
        private bool _sprinting;
        
        private Impulse _impulse;

        public void Awake()
        {
            _inputBuffer = new InputBuffer();
            
            _localEvents = GetComponent<LocalEventBus>() ?? (IEventBus)GlobalEventBus.Instance;
            _globalEvents = GlobalEventBus.Instance;
        }
        
        private void OnEnable()
        {
            _localEvents?.Subscribe<ImpulseAppliedEvent>(this, OnImpulseApplied);

            _globalEvents?.Subscribe<MoveInputEvent>(this, OnMoveInput);
            _globalEvents?.Subscribe<SprintInputEvent>(this, OnSprintInput);
            _globalEvents?.Subscribe<JumpInputEvent>(this, OnJumpInput);
            _globalEvents?.Subscribe<DashInputEvent>(this, OnDashInput);
            _globalEvents?.Subscribe<AttackInputEvent>(this, OnAttackInput);
            _globalEvents?.Subscribe<InteractInputEvent>(this, OnInteractInput);
        }

        private void OnDisable()
        {
            _localEvents?.Unsubscribe<ImpulseAppliedEvent>(OnImpulseApplied);

            _globalEvents?.Unsubscribe<MoveInputEvent>(OnMoveInput);
            _globalEvents?.Unsubscribe<SprintInputEvent>(OnSprintInput);
            _globalEvents?.Unsubscribe<JumpInputEvent>(OnJumpInput);
            _globalEvents?.Unsubscribe<DashInputEvent>(OnDashInput);
            _globalEvents?.Unsubscribe<AttackInputEvent>(OnAttackInput);
            _globalEvents?.Unsubscribe<InteractInputEvent>(OnInteractInput);
        }

        public PlayerInput Collect()
        {
            if (_inputBuffer == null)
            {
                return new PlayerInput();
            }
            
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
            if (e.target != gameObject)
            {
                return;
            }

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