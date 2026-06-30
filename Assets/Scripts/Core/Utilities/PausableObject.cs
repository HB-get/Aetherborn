using UnityEngine;
using Aetherborn.Core.Services;

namespace Aetherborn.Core.Utilities
{
    /// <summary>
    /// Handles pausing and unpausing an object's main behaviour script via the pause service.
    /// </summary>
    public sealed class PausableObject : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour _target; // The script to disable on pause
        private bool _wasEnabled = true;
        private PauseService _pauseService;

        public void Init(PauseService pauseService, MonoBehaviour newTarget)
        {
            _pauseService = pauseService;
            _pauseService.PauseChanged += OnPauseChanged;
            _target = newTarget;
            OnPauseChanged(_pauseService.IsPaused);
        }

        /// <summary>
        /// Register pause events on enable
        /// </summary>
        void OnEnable()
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
        void OnDisable()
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
        void OnPauseChanged(bool paused)
        {
            if (_target == null)
            {
                return;
            }

            if (paused)
            {
                _wasEnabled = _target.enabled;
                _target.enabled = false;
            }
            else
            {
                _target.enabled = _wasEnabled;
            }
        }
    }
}
