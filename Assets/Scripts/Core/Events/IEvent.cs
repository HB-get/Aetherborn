using UnityEngine;

namespace Aetherborn.Core.Events
{
    /// <summary>
    /// Interface used by all bussed events
    /// </summary>
    public interface IEvent
    {
        Object Source { get; }
    }
}