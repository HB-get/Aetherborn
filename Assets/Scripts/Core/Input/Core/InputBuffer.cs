using System.Collections.Generic;
using Aetherborn.Core.Constants;
using UnityEngine;

namespace Aetherborn.Core.Utilities
{ 
    /// <summary>
    /// Buffers input commands for a short time to allow for input queuing and timing-based flags
    /// </summary>
    public sealed class InputBuffer
    {
        private readonly Dictionary<InputTypes, float> _bufferedInputs = new();
        private readonly List<InputTypes> _expiredInputs = new();
        private const float BufferTime = 0.1f;

        /// <summary>
        /// Add an input to the buffer with current timestamp
        /// </summary>
        public void AddInput(InputTypes inputName)
        {
            _bufferedInputs[inputName] = Time.fixedTime;
            
            RemoveExpiredInputs();
        }

        /// <summary>
        /// Check if an input is currently active (within buffer time)
        /// </summary>
        public bool IsInputActive(InputTypes inputType)
        {
            RemoveExpiredInputs();
            
            if (!_bufferedInputs.TryGetValue(inputType, out float inputTime))
            {
                return false;
            }

            return Time.fixedTime - inputTime <= BufferTime;
        }

        /// <summary>
        /// Consume an input from the buffer (removes it and returns true if found and valid)
        /// </summary>
        public bool ConsumeInput(InputTypes inputType)
        {
            RemoveExpiredInputs();

            return _bufferedInputs.Remove(inputType);
        }

        /// <summary>
        /// Clear all buffered inputs
        /// </summary>
        public void Clear()
        {
            _bufferedInputs.Clear();
        }

        /// <summary>
        /// Removes expired inputs from both the buffer and active dictionary
        /// </summary>
        private void RemoveExpiredInputs()
        {
            _expiredInputs.Clear();
            float currentTime = Time.fixedTime;
            
            foreach (KeyValuePair<InputTypes, float> pair in _bufferedInputs)
            {
                if (currentTime - pair.Value > BufferTime)
                {
                    _expiredInputs.Add(pair.Key);
                }
            }

            foreach (InputTypes input in _expiredInputs)
            {
                _bufferedInputs.Remove(input);
            }
        }
    }
}
