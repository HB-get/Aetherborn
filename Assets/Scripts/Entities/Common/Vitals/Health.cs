using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Component for objects that have health and can be damaged
    /// </summary>
    public class Health : MonoBehaviour, IDamageable
    {
        [field: SerializeField] public float Maximum { get; set; } = 100;
        [field: SerializeField] public float Current { get; set; } = 100;

        public void ApplyDamage(float amount) => TakeDamage(amount);
        
        public void TakeDamage(float amount)
        {
            Current -= amount;
            if (Current > 0)
            {
                return;
            }

            Debug.Log($"{name} is dead.");
            Destroy(gameObject);
        }
    }
}