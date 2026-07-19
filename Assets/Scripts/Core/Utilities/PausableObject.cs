using UnityEngine;
using Aetherborn.Core.Services;

namespace Aetherborn.Core.Utilities
{
    /// <summary>
    /// Handles pausing and unpausing an object's main behaviour script via the pause service.
    /// </summary>
    public sealed class PausableObject : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour target; // The script to disable on pause
        private bool _wasEnabled = true;
        private PauseService _pauseService;

        public void Init(PauseService pauseService, MonoBehaviour newTarget)
        {
            _pauseService = pauseService;
            _pauseService.PauseChanged += OnPauseChanged;
            target = newTarget;
            OnPauseChanged(_pauseService.IsPaused);
        }

        /// <summary>
        /// Register pause events on enable
        /// </summary>
        private void OnEnable()
        {
            if (_pauseService == null)
            {
                return;
            }

            _pauseService.PauseChanged += OnPauseChanged;
            OnPauseChanged(_pauseService.IsPaused);
        }

        /// <summary>
        /// Deregister pause events on disable
        /// </summary>
        private void OnDisable()
        {
            if (_pauseService != null)
            {
                _pauseService.PauseChanged -= OnPauseChanged;
            }
        }

        private void OnDestroy()
        {
            OnDisable();
        }

        /// <summary>
        /// Event that occurs when the game is paused or unpaused
        /// </summary>
        private void OnPauseChanged(bool paused)
        {
            if (target == null)
            {
                return;
            }

            if (paused)
            {
                _wasEnabled = target.enabled;
                target.enabled = false;
            }
            else
            {
                target.enabled = _wasEnabled;
            }
        }
    }
}
