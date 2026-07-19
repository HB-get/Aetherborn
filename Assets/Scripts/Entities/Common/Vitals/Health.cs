using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Component for objects that have health and can be damaged
    /// </summary>
    public class Health : MonoBehaviour
    {
        public float maximum = 100;
        public float current = 100;

        public void TakeDamage(float amount)
        {
            current -= amount;
            if (current > 0)
            {
                return;
            }

            Debug.Log($"{name} is dead.");
            Destroy(gameObject);
        }
    }
}