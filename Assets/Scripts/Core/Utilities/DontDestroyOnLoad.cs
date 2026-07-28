using UnityEngine;

namespace Aetherborn.Core.Utilities
{
    /// <summary>
    /// Attach to objects to give them the DontDestroyOnLoad property
    /// </summary>
    public class DontDestroyOnLoad : MonoBehaviour
    {
        private void Awake()
        {
            DontDestroyOnLoad(this);
        }
    }
}