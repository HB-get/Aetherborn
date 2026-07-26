using Aetherborn.Core.Events;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aetherborn.Core.Input
{
    /// <summary>
    /// Service class that controls action maps and exposes action map events as channels
    /// </summary>
    public sealed class InputManager : EventBus,
        GameInput.IPlayerActions,
        GameInput.ICameraActions,
        GameInput.IGameActions,
        GameInput.IUIActions
    {
        private GameInput _input;
        public static IEventBus Bus { get; private set; }

        private void Awake()
        {
            _input = new GameInput();
            Bus = this;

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

        public void OnMove(InputAction.CallbackContext ctx)
        {
            if (ctx.performed || ctx.canceled)
            {
                Bus.Publish(
                    new MoveInputEvent(this, ctx.ReadValue<Vector2>())
                    );
            }
        }

        public void OnSprint(InputAction.CallbackContext ctx)
        {
            if (ctx.performed)
            {
                Bus.Publish(
                    new SprintInputEvent(this, true)
                    );
            }
            else if (ctx.canceled)
            {
                Bus.Publish(
                    new SprintInputEvent(this, false)
                    );
            }
        }

        public void OnJump(InputAction.CallbackContext ctx)
        {
            if (ctx.started)
            {
                Bus.Publish(
                    new JumpInputEvent(this)
                    );
            }
        }

        public void OnDash(InputAction.CallbackContext ctx)
        {
            if (ctx.started)
            {
                Bus.Publish(
                    new DashInputEvent(this)
                    );
            }
        }

        public void OnAttack(InputAction.CallbackContext ctx)
        {
            if (ctx.performed)
            {
                Bus.Publish(
                    new AttackInputEvent(this)
                    );
            }
        }

        public void OnInteract(InputAction.CallbackContext ctx)
        {
            if (ctx.started)
            {
                Bus.Publish(
                    new InteractInputEvent(this)
                    );
            }
        }

        public void OnLook(InputAction.CallbackContext ctx)
        {
            if (ctx.performed || ctx.canceled)
            {
                Bus.Publish(
                    new LookEvent(this, ctx.ReadValue<Vector2>())
                    );
            }
        }

        public void OnZoom(InputAction.CallbackContext ctx)
        {
            if (ctx.performed)
            {
                Bus.Publish(
                    new ZoomEvent(gameObject, ctx.ReadValue<float>())
                    );
            }
        }

        public void OnFreeLook(InputAction.CallbackContext ctx)
        {
            if (ctx.performed)
            {
                Bus.Publish(
                    new FreeLookEvent(this, true)
                    );
            }
            else if (ctx.canceled)
            {
                Bus.Publish(
                    new FreeLookEvent(this, false)
                    );
            }
        }

        public void OnPause(InputAction.CallbackContext ctx)
        {
            if (ctx.started)
            {
                Bus.Publish(
                    new PauseInputEvent(this)
                );
            }
        }

        #endregion
    }
}
