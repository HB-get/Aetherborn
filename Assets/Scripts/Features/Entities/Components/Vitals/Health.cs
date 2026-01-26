using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Component for objects that have health and can be damaged
    /// </summary>
    public class Health : MonoBehaviour
    {
        public float Maximum = 100;
        public float Current = 100;

        public void TakeDamage(float amount)
        {
            Current -= amount;
            if (Current <= 0)
            {
                Debug.Log($"{name} is dead.");
                Destroy(gameObject);
            }
        }
    }
}