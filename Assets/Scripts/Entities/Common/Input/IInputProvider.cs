using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Non-generic base interface
    /// </summary>
    public interface IInputProvider
    {
        public Impulse Impulse { get; set; }
        
    }

    /// <summary>
    /// Gathers information that can be used by BehaviourControllers to make decisions
    /// </summary>
    public interface IInputProvider<out TInput> : IInputProvider
        where TInput : IInput
    {
        /// <summary>
        /// Get the decision input for the current physics frame
        /// </summary>
        public TInput Collect();
    }
}