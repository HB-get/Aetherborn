namespace Aetherborn.Core.Services
{
    /// <summary>
    /// Interface for services that update every frame
    /// </summary>
    public interface IUpdatableService : IService
    {
        void Tick();
    }
}