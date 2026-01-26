using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Provides Input for enemies that can be collected and supplied to their behaviour controller
    /// </summary>
    public class EnemyInputProvider : MonoBehaviour, IInputProvider<EnemyInput>
    {
        public Impulse Impulse { get; set; }

        public EnemyInput Collect()
        {
            return new EnemyInput();
        }
    }
}