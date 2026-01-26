namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Interface for data structures used to communicate between input providers and behaviour controllers
    /// </summary>
    public interface IInput
    {
        public Impulse Impulse { get; set; }
    }
}