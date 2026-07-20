using Aetherborn.Core.Constants;
using Aetherborn.Core.Services;
using Aetherborn.Core.Utilities;
using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Handles player input
    /// </summary>
    public sealed class PlayerInputProvider : MonoBehaviour, IInputProvider<PlayerInput>
    {
        public Impulse Impulse { get; set; }

        [SerializeField] private Transform cameraTransform;
        private InputBuffer _inputBuffer;
        private InputService.PlayerInputChannel _playerInputs;

        private Vector2 _inputDirection;
        private bool _sprinting;

        public void Awake()
        {
            _inputBuffer = new InputBuffer();

            _playerInputs = ServiceManager.GetService<InputService>().Player;
        }
        
        public PlayerInput Collect()
        {
            if (_inputBuffer == null)
            {
                return new PlayerInput();
            }
            
            var input = new PlayerInput
            {
                Impulse = Impulse,
                buffer = _inputBuffer,
                inputDirection = _inputDirection,
                cameraTransform = cameraTransform,
                sprinting = _sprinting,
                jumpTrigger = _inputBuffer.IsInputActive(InputTypes.Jump),
                dashTrigger = _inputBuffer.IsInputActive(InputTypes.Dash),
                attackTrigger = _inputBuffer.IsInputActive(InputTypes.Attack),
                interactTrigger = _inputBuffer.IsInputActive(InputTypes.Interact),
            };

            Impulse = Impulse.Default;

            return input;
        }
        
        private void OnEnable()
        {
            if (_playerInputs == null)
            {
                return;
            }

            _playerInputs.Move += OnMoveInput;
            _playerInputs.Sprint += OnSprintInput;
            _playerInputs.Jump += OnJumpInput;
            _playerInputs.Dash += OnDashInput;
            _playerInputs.Attack += OnAttackInput;
            _playerInputs.Interact += OnInteractInput;
        }

        private void OnDisable()
        {
            if (_playerInputs == null)
            {
                return;
            }

            _playerInputs.Move -= OnMoveInput;
            _playerInputs.Sprint -= OnSprintInput;
            _playerInputs.Jump -= OnJumpInput;
            _playerInputs.Dash -= OnDashInput;
            _playerInputs.Attack -= OnAttackInput;
            _playerInputs.Interact -= OnInteractInput;
        }

        private void OnDestroy()
        {
            OnDisable();
        }
        
        private void OnMoveInput(Vector2 moveInput)
        {
            _inputDirection = moveInput;
        }

        private void OnSprintInput(bool sprinting)
        {
            _sprinting = sprinting;
        }

        private void OnJumpInput()
        {
            _inputBuffer?.AddInput(InputTypes.Jump);
        }

        private void OnDashInput()
        {
            _inputBuffer?.AddInput(InputTypes.Dash);
        }

        private void OnAttackInput()
        {
            _inputBuffer?.AddInput(InputTypes.Attack);
        }

        private void OnInteractInput()
        {
            _inputBuffer?.AddInput(InputTypes.Interact);
        }
    }
}