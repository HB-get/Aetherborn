using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Data structure for contacts
    /// </summary>
    public struct ContactHit
    {
        public Collider Col {get; set;}

        public Vector3 Point {get; set;}
        public Vector3 Normal {get; set;}
        public Vector3 Velocity {get; set;}

        public ContactType Type {get; set;}
        public IAttack Attack {get; set;}
    }
}