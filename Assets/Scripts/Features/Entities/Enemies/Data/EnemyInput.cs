using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Data structure used by Enemies to communicate from IInputProvider to IBehaviourController
    /// Produced by a service for enemies to use
    /// </summary>
    public struct EnemyInput : IInput
    {
        public Impulse Impulse { get; set; }
        public Vector3 PlayerLocation;
    }
}