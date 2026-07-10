using Aetherborn.Core.Services;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aetherborn.Core.Bootstrap
{
    /// <summary>
    /// Initialize the game services and load the initial level
    /// </summary>
    public class Bootstrapper : MonoBehaviour 
    {
        [SerializeField] private string _initialSceneName = "WorkingScene";

        private IEnumerator Start()
        {
            // Set up services
            yield return StartCoroutine(BootstrapServices());

            // Load the real scene
            yield return SceneManager.LoadSceneAsync(_initialSceneName, LoadSceneMode.Single);

            // No longer needed, destroy self
            Destroy(gameObject);
        }

        /// <summary>
        /// Create, register, and initialize all services
        /// </summary>
        private IEnumerator BootstrapServices()
        {
            while (!ServiceManager.IsReady)
            {
                yield return null;
            }

            var inputService = new InputService();
            ServiceManager.RegisterService<InputService>(inputService);

            var pauseService = new PauseService();
            pauseService.Configure(inputService);
            ServiceManager.RegisterService<PauseService>(pauseService);

            var preferencesService = new GameSettingsService();
            ServiceManager.RegisterService<GameSettingsService>(preferencesService);

            yield return StartCoroutine(ServiceManager.CompleteRegistration());
        }

    }
}
