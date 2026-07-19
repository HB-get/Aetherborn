using System;
using UnityEngine;

namespace Aetherborn.Core.Services
{
    /// <summary>
    /// Central pause service that toggles Time.timeScale and publishes state changes.
    /// Can be driven by input handlers or UI buttons.
    /// </summary>
    public sealed class PauseService : IService
    {
        private InputService.GameInputChannel _gameChannel;
        private InputService.UIInputChannel _uiChannel;

        public bool IsPaused { get; private set; }

        public event Action<bool> PauseChanged = delegate { };

        public void Configure(InputService inputService)
        {
            _gameChannel = inputService.Game;
            _uiChannel = inputService.UI;

            _gameChannel.Pause += Toggle;
            _uiChannel.Pause += Toggle;
        }

        /// <summary>
        /// Set whether the game is currently paused or not
        /// </summary>
        private void SetPaused(bool paused)
        {
            if (IsPaused == paused)
            {
                return;
            }

            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            
            PauseChanged?.Invoke(paused);
        }

        /// <summary>
        /// Toggle the current paused status (true -> false or false -> true)
        /// </summary>
        private void Toggle() => SetPaused(!IsPaused);
    }
}
