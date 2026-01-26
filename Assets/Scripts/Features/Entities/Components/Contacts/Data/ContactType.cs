using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Enum for different categories of contacts, handled differently by contact resolvers
    /// </summary>
    public enum ContactType
    {
        SweepContact,
        AttackEvent,
        VolumeEvent,
    }
}