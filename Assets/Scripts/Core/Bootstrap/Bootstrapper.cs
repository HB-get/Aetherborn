using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aetherborn.Core.Bootstrap
{
    /// <summary>
    /// Run any necessary initialisation and
    /// Load the initial scene
    /// </summary>
    public class Bootstrapper : MonoBehaviour 
    {
        [SerializeField] private string initialSceneName = "WorkingScene";

        private IEnumerator Start()
        {
            // Load the real scene
            yield return SceneManager.LoadSceneAsync(initialSceneName, LoadSceneMode.Single);

            // No longer needed, destroy self
            Destroy(gameObject);
        }
    }
}
