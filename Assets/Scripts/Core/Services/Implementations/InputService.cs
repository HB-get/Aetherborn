using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aetherborn.Core.Services
{
    /// <summary>
    /// Service class that controls action maps and exposes action map events as channels
    /// </summary>
    public sealed class InputService : IService,
        GameInput.IPlayerActions,
        GameInput.ICameraActions,
        GameInput.IGameActions,
        GameInput.IUIActions
    {
        private readonly Dictionary<Type, InputActionMap> _channelMap;
        private readonly GameInput _input;

        public PlayerInputChannel Player { get; }
        public CameraInputChannel Camera { get; }
        public GameInputChannel Game { get; }
        public UIInputChannel UI { get; }

        public InputService()
        {
            _input = new GameInput();

            Player = new PlayerInputChannel();
            Camera = new CameraInputChannel();
            Game = new GameInputChannel();
            UI = new UIInputChannel();

            _input.Player.SetCallbacks(this);
            _input.Camera.SetCallbacks(this);
            _input.Game.SetCallbacks(this);
            _input.UI.SetCallbacks(this);

            // Map channel types to action maps
            _channelMap = new Dictionary<Type, InputActionMap>
            {
                { typeof(PlayerInputChannel), _input.Player },
                { typeof(CameraInputChannel), _input.Camera },
                { typeof(GameInputChannel),   _input.Game },
                { typeof(UIInputChannel),     _input.UI },
            };

            EnableGameplayControls();
        }

        /// <summary>
        /// Enable a channel
        /// </summary>
        public void EnableChannel<T>(T channel)
        {
            if (_channelMap.TryGetValue(typeof(T), out InputActionMap map))
            {
                map.Enable();
            }
            else
            {
                Debug.LogWarning($"No action map registered for channel {typeof(T).Name}");
            }
        }


        /// <summary>
        /// Disable a channel
        /// </summary>
        public void DisableChannel<T>(T channel)
        {
            if (_channelMap.TryGetValue(typeof(T), out InputActionMap map))
            {
                map.Disable();
            }
            else
            {
                Debug.LogWarning($"No action map registered for channel {typeof(T).Name}");
            }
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
                Player.RaiseMove(context.ReadValue<Vector2>());
            }
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                Player.RaiseSprint(true);
            }
            else if (context.canceled)
            {
                Player.RaiseSprint(false);
            }
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                Player.RaiseJump();
            }
        }

        public void OnDash(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                Player.RaiseDash();
            }
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                Player.RaiseAttack();
            }
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                Player.RaiseInteract();
            }
        }

        public void OnLook(InputAction.CallbackContext context)
        {
            if (context.performed || context.canceled)
            {
                Camera.RaiseLook(context.ReadValue<Vector2>());
            }
        }

        public void OnZoom(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                Camera.RaiseZoom(context.ReadValue<float>());
            }
        }

        public void OnFreeLook(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                Camera.RaiseFreeLook(true);
            }
            else if (context.canceled)
            {
                Camera.RaiseFreeLook(false);
            }
        }

        public void OnPause(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                Game.RaisePause();
            }
        }

        #endregion

        #region Channels

        public sealed class PlayerInputChannel
        {
            public event Action<Vector2> Move = delegate { };
            public event Action<bool> Sprint = delegate { };
            public event Action Jump = delegate { };
            public event Action Dash = delegate { };
            public event Action Attack = delegate { };
            public event Action Interact = delegate { };

            internal void RaiseMove(Vector2 direction) => Move(direction);
            internal void RaiseSprint(bool sprinting) => Sprint(sprinting);
            internal void RaiseJump() => Jump();
            internal void RaiseDash() => Dash();
            internal void RaiseAttack() => Attack();
            internal void RaiseInteract() => Interact();
        }

        public sealed class CameraInputChannel
        {
            public event Action<Vector2> Look = delegate { };
            public event Action<float> Zoom = delegate { };
            public event Action<bool> FreeLook = delegate { };

            internal void RaiseLook(Vector2 delta) => Look(delta);
            internal void RaiseZoom(float value) => Zoom(value);
            internal void RaiseFreeLook(bool enabled) => FreeLook(enabled);
        }

        public sealed class GameInputChannel
        {
            public event Action Pause = delegate { };

            internal void RaisePause() => Pause();
        }

        public sealed class UIInputChannel
        {
            public event Action Pause = delegate { };

            internal void RaisePause() => Pause();
        }

        #endregion
    }
}
