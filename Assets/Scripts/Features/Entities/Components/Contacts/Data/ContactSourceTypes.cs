using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Enum for different categories of objects that can have a contact resolver
    /// Used to determine if a contact effect will apply to the object it's on
    /// </summary>
    public enum ContactSourceTypes
    {
        PlayerBody,
        PlayerAttack,
        EnemyBody,
        EnemyAttack,
        Environment,
        Pushable,
        Destructible
    }

}