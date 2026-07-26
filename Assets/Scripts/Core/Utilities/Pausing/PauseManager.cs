using Aetherborn.Core.Events;
using Aetherborn.Core.Input;
using UnityEngine;

namespace Aetherborn.Core.Utilities
{
    /// <summary>
    /// Central pause service that toggles Time.timeScale and publishes state changes.
    /// Can be driven by input handlers or UI buttons.
    /// </summary>
    public sealed class PauseManager  : EventBus
    {
        public static IEventBus Bus {get; private set;}
        
        private IEventBus _inputBus;
        private bool _isPaused;

        private void Awake()
        {
            Bus = this;
            _inputBus = InputManager.Bus;
        }

        private void OnEnable()
        {
            _inputBus?.Subscribe<PauseInputEvent>(this, OnPauseInput);
        }

        private void OnDisable()
        {
            _inputBus?.Unsubscribe<PauseInputEvent>(OnPauseInput);
        }
        
        /// <summary>
        /// Toggle the current paused status (true -> false or false -> true)
        /// </summary>
        private void OnPauseInput(PauseInputEvent e) => SetPaused(!_isPaused);

        /// <summary>
        /// Set whether the game is currently paused or not
        /// </summary>
        private void SetPaused(bool newPaused)
        {
            if (_isPaused == newPaused)
            {
                return;
            }

            _isPaused = newPaused;
            
            Time.timeScale = _isPaused ? 0f : 1f;
            Bus.Publish(
                new PauseGameEvent(this, _isPaused)
                );
        }
    }
}
