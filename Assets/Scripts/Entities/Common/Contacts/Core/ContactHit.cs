using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Data structure for contacts
    /// </summary>
    public struct ContactHit
    {
        public Collider col;

        public Vector3 point;
        public Vector3 normal;
        public Vector3 velocity;

        public ContactType type;
        public IAttack attack;
    }
}