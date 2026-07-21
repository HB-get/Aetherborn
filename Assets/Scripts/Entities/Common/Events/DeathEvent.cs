using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public readonly struct DeathEvent
    {
        public readonly MonoBehaviour target;
        public DeathEvent(MonoBehaviour target) => this.target = target;
    }
}