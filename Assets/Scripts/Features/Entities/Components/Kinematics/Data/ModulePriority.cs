using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Enum used to order kinematics modules
    /// </summary>
    public enum ModulePriority
    {
        Movement = 10,
        Ledge = 20,
        Wall = 30,
        Ground = 40,
        Collision = 50,
        Rotation = 60
    }
}