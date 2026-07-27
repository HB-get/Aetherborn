using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Enemies
{
    /// <summary>
    /// Data structure used by Enemies to communicate from IInputProvider to IBehaviourController
    /// Produced by a service for enemies to use
    /// </summary>
    public struct EnemyInput : IInput
    {
        // IInput
        public Impulse Impulse { get; set; }
        
        // Enemy
        public Vector3 PlayerLocation { get; set; }
    }
}