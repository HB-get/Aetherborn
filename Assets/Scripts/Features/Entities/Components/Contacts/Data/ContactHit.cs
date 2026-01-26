using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Data structure for contacts
    /// </summary>
    public struct ContactHit
    {
        public Collider Col;

        public Vector3 Point;
        public Vector3 Normal;
        public Vector3 Velocity;

        public ContactType Type;
        public IAttack Attack;
    }
}