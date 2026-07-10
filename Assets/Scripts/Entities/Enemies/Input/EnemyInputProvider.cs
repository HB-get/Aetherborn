using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Enemies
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