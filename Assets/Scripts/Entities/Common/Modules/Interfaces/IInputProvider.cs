namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Gathers information that can be used by BehaviourControllers to make decisions
    /// </summary>
    public interface IInputProvider<out TInput> where TInput : IInput
    {
        /// <summary>
        /// Get the decision input for the current physics frame
        /// </summary>
        public TInput Collect();
    }
}