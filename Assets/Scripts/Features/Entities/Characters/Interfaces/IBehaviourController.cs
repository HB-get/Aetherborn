using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Used by characters to decide on behaviour and communicate intent each physics frame
    /// </summary>
    public interface IBehaviourController<TInput>
        where TInput : IInput
    {
        /// <summary>
        /// Update for the current physics frame and return a BehaviourFrame
        /// </summary>
        public BehaviourFrame Tick(IBehaviourContext context, TInput input);
    }
}