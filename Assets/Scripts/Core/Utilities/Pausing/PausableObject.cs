using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Core.Utilities
{
    /// <summary>
    /// Handles pausing and unpausing an object's main behaviour script via the pause service.
    /// </summary>
    public sealed class PausableObject : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour target; // The script to disable on pause
        private bool _wasEnabled = true;
        private IEventBus _globalEvents;

        private void Awake()
        {
            _globalEvents = GlobalEventBus.Instance;

            // ReSharper disable once InvertIf
            if (!target)
            {
                Debug.LogError($"{name} PausableObject target is not set.");
                gameObject.SetActive(false);
            }
        }

        private void OnEnable()
        {
            _globalEvents?.Subscribe<PauseGameEvent>(this, OnPauseGame);
        }

        private void OnDisable()
        {
            _globalEvents?.Unsubscribe<PauseGameEvent>(OnPauseGame);
        }

        /// <summary>
        /// Event that occurs when the game is paused or unpaused
        /// </summary>
        private void OnPauseGame(PauseGameEvent e)
        {
            if (!target)
            {
                return;
            }

            if (e.isPaused)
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
