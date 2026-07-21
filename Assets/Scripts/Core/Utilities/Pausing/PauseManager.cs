using Aetherborn.Core.Events;
using Aetherborn.Core.Input;
using UnityEngine;

namespace Aetherborn.Core.Utilities
{
    /// <summary>
    /// Central pause service that toggles Time.timeScale and publishes state changes.
    /// Can be driven by input handlers or UI buttons.
    /// </summary>
    public sealed class PauseManager  : MonoBehaviour
    {
        private bool _isPaused;
        private IEventBus _globalEvents;

        private void Awake()
        {
            _globalEvents = GlobalEventBus.Instance;
        }

        private void OnEnable()
        {
            _globalEvents?.Subscribe<PauseInputEvent>(this, OnPauseInput);
        }

        private void OnDisable()
        {
            _globalEvents?.Unsubscribe<PauseInputEvent>(OnPauseInput);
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
            _globalEvents.Publish(
                new PauseGameEvent(this, _isPaused)
                );
        }
    }
}
