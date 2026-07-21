using Aetherborn.Core.Events;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aetherborn.Core.Input
{
    /// <summary>
    /// Service class that controls action maps and exposes action map events as channels
    /// </summary>
    public sealed class InputManager : MonoBehaviour,
        GameInput.IPlayerActions,
        GameInput.ICameraActions,
        GameInput.IGameActions,
        GameInput.IUIActions
    {
        private GameInput _input;
        private IEventBus _globalBus;

        private void Awake()
        {
            _input = new GameInput();
            _globalBus = GlobalEventBus.Instance;

            _input.Player.SetCallbacks(this);
            _input.Camera.SetCallbacks(this);
            _input.Game.SetCallbacks(this);
            _input.UI.SetCallbacks(this);

            EnableGameplayControls();
        }

        /// <summary>
        /// Disable every action map.
        /// </summary>
        public void DisableAllControls() => _input.Disable();

        /// <summary>
        /// Enable the default gameplay action maps (player, camera, game).
        /// </summary>
        private void EnableGameplayControls()
        {
            _input.Player.Enable();
            _input.Camera.Enable();
            _input.Game.Enable();
            _input.UI.Disable();
        }

        /// <summary>
        /// Enable only the UI map (if defined) and disable gameplay maps.
        /// </summary>
        public void EnableUiControls()
        {
            _input.Player.Disable();
            _input.Camera.Disable();
            _input.Game.Disable();
            _input.UI.Enable();
        }

        #region GameInput callbacks

        public void OnMove(InputAction.CallbackContext context)
        {
            if (context.performed || context.canceled)
            {
                _globalBus.Publish(
                    new MoveInputEvent(this, context.ReadValue<Vector2>())
                    );
            }
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                _globalBus.Publish(
                    new SprintInputEvent(this, true)
                    );
            }
            else if (context.canceled)
            {
                _globalBus.Publish(
                    new SprintInputEvent(this, false)
                    );
            }
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                _globalBus.Publish(
                    new JumpInputEvent(this)
                    );
            }
        }

        public void OnDash(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                _globalBus.Publish(
                    new DashInputEvent(this)
                    );
            }
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                _globalBus.Publish(
                    new AttackInputEvent(this)
                    );
            }
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                _globalBus.Publish(
                    new InteractInputEvent(this)
                    );
            }
        }

        public void OnLook(InputAction.CallbackContext context)
        {
            if (context.performed || context.canceled)
            {
                _globalBus.Publish(
                    new LookEvent(this, context.ReadValue<Vector2>())
                    );
            }
        }

        public void OnZoom(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                _globalBus.Publish(
                    new ZoomEvent(gameObject, context.ReadValue<float>())
                    );
            }
        }

        public void OnFreeLook(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                _globalBus.Publish(
                    new FreeLookEvent(this, true)
                    );
            }
            else if (context.canceled)
            {
                _globalBus.Publish(
                    new FreeLookEvent(this, false)
                    );
            }
        }

        public void OnPause(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                _globalBus.Publish(
                    new PauseInputEvent(this)
                );
            }
        }

        #endregion
    }
}
