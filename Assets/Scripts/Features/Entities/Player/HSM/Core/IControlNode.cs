using Aetherborn.Features.Entities;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Interface for behaviour elements that can interrupt each other, used to define the rules of doing so
    /// </summary>
    public interface IControlNode
    {
        /// <summary>
        /// Value that determines if the state can be interrupted
        /// Interruptions are only allowed by another state with a higher priority
        /// </summary>
        public ControlPriority InterruptPriority { get; }
    }
}