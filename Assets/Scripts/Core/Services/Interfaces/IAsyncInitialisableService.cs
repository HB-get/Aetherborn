using System.Collections;

namespace Aetherborn.Core.Services
{
    /// <summary>
    /// Interface for services that require an async initialization
    /// </summary>
    public interface IAsyncInitialisableService : IService
    {
        IEnumerator AsyncInitialise();
    }
}