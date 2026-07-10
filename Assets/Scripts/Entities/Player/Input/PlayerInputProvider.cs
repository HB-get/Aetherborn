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

        [SerializeField] private Transform _cameraTransform;
        private InputBuffer _inputBuffer;
        private InputService.PlayerInputChannel _playerInputs;

        private Vector2 _inputDirection;
        private bool _sprinting;

        public void Awake()
        {
            _inputBuffer = new InputBuffer();

            _playerInputs = ServiceManager.GetService<InputService>().Player;
        }

        void Update()
        {
            if (_inputBuffer == null)
            {
                return;
            }

            _inputBuffer.Tick();
        }

        void OnEnable()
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

        void OnDisable()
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

        void OnDestroy()
        {
            OnDisable();
        }

        public PlayerInput Collect()
        {
            if (_inputBuffer == null)
            {
                return new PlayerInput();
            }
            
            var input = new PlayerInput()
            {
                Impulse = Impulse,
                Buffer = _inputBuffer,
                InputDirection = _inputDirection,
                CameraTransform = _cameraTransform,
                Sprinting = _sprinting,
                JumpTrigger = _inputBuffer.IsInputActive(InputNames.Jump),
                DashTrigger = _inputBuffer.IsInputActive(InputNames.Dash),
                AttackTrigger = _inputBuffer.IsInputActive(InputNames.Attack),
                InteractTrigger = _inputBuffer.IsInputActive(InputNames.Interact),
            };

            Impulse = Impulse.Default;

            return input;
        }

        void OnMoveInput(Vector2 moveInput)
        {
            _inputDirection = moveInput;
        }

        void OnSprintInput(bool sprinting)
        {
            _sprinting = sprinting;
        }

        void OnJumpInput()
        {
            _inputBuffer?.AddInput(InputNames.Jump);
        }

        void OnDashInput()
        {
            _inputBuffer?.AddInput(InputNames.Dash);
        }

        void OnAttackInput()
        {
            _inputBuffer?.AddInput(InputNames.Attack);
        }

        void OnInteractInput()
        {
            _inputBuffer?.AddInput(InputNames.Interact);
        }
    }
}