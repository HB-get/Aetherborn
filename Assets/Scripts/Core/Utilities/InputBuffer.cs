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

        private readonly Queue<BufferedInput> _buffer = new();
        private readonly Dictionary<string, BufferedInput> _activeInputs = new();
        private float _bufferTime = 0.1f;

        /// <summary>
        /// The time window for buffered inputs (in seconds)
        /// </summary>
        public float BufferTime
        {
            get => _bufferTime;
            set => _bufferTime = Mathf.Max(0f, value);
        }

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

            _buffer.Enqueue(bufferedInput);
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

            // Rebuild queue without the consumed input
            int bufferCount = _buffer.Count;
            for (int i = 0; i < bufferCount; i++)
            {
                var item = _buffer.Dequeue();
                if (item.InputName != inputName)
                {
                    _buffer.Enqueue(item);
                }
            }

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
            _buffer.Clear();
            _activeInputs.Clear();
        }

        /// <summary>
        /// Removes expired inputs from both the buffer and active dictionary
        /// </summary>
        private void RemoveExpiredInputs()
        {
            float currentTime = Time.time;

            // Remove expired items from the front of the queue
            while (_buffer.Count > 0 && currentTime - _buffer.Peek().TimeStamp > _bufferTime)
            {
                var expired = _buffer.Dequeue();

                // Remove from active inputs if it matches
                if (_activeInputs.TryGetValue(expired.InputName, out var active) &&
                    active.TimeStamp == expired.TimeStamp)
                {
                    _activeInputs.Remove(expired.InputName);
                }
            }
        }
    }
}
