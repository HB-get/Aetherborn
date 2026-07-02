using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Core.Utilities
{ 
    /// <summary>
    /// Buffers input commands for a short time to allow for input queuing and timing-based flags
    /// </summary>
    public sealed class InputBuffer
    {
        private struct BufferedInput
        {
            public string InputName;
            public float TimeStamp;
        }

        private readonly Dictionary<string, BufferedInput> _activeInputs = new();
        private readonly List<string> _expiredInput = new();
        private float _bufferTime = 0.1f;

        /// <summary>
        /// Add an input to the buffer with current timestamp
        /// </summary>
        public void AddInput(string inputName)
        {
            var bufferedInput = new BufferedInput
            {
                InputName = inputName,
                TimeStamp = Time.time
            };

            _activeInputs[inputName] = bufferedInput;
        }

        /// <summary>
        /// Check if an input is currently active (within buffer time)
        /// </summary>
        public bool IsInputActive(string inputName)
        {
            if (!_activeInputs.TryGetValue(inputName, out var input))
            {
                return false;
            }

            return Time.time - input.TimeStamp <= _bufferTime;
        }

        /// <summary>
        /// Consume an input from the buffer (removes it and returns true if found and valid)
        /// </summary>
        public bool ConsumeInput(string inputName)
        {
            RemoveExpiredInputs();

            if (!_activeInputs.TryGetValue(inputName, out var input))
            {
                return false;
            }

            _activeInputs.Remove(inputName);

            return true;
        }

        /// <summary>
        /// Update the buffer, removing expired inputs
        /// </summary>
        public void Tick()
        {
            RemoveExpiredInputs();
        }

        /// <summary>
        /// Clear all buffered inputs
        /// </summary>
        public void Clear()
        {
            _activeInputs.Clear();
        }

        /// <summary>
        /// Removes expired inputs from both the buffer and active dictionary
        /// </summary>
        private void RemoveExpiredInputs()
        {
            _expiredInput.Clear();
            float currentTime = Time.time;

            foreach (var input in _activeInputs.Keys)
            {
                if (_activeInputs.TryGetValue(input, out var active) 
                    && !IsInputActive(input))
                {
                    _expiredInput.Add(input);
                }
            }

            foreach (var input in _expiredInput)
            {
                _activeInputs.Remove(input);
            }
        }
    }
}
