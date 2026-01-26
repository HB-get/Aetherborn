namespace Aetherborn.Core.Services
{
    /// <summary>
    /// Interface for services that update every physics frame
    /// </summary>
    public interface IFixedUpdatableService : IService
    {
        void FixedTick();
    }
}