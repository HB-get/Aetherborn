using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public readonly struct HealthChangedEvent
    {
        public readonly int newHealth;
        public readonly float maxHealth;
        public readonly MonoBehaviour target; // the entity whose health changed

        public HealthChangedEvent(int newHealth, float maxHealth, MonoBehaviour target)
        {
            this.newHealth = newHealth;
            this.maxHealth = maxHealth;
            this.target = target;
        }
    }
}