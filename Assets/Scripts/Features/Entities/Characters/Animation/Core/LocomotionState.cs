using UnityEngine;

namespace Aetherborn
{
    public struct LocomotionState
    {
        public LocomotionType LocomotionType;
        public int Phase;
        public float Speed;
        public bool Grounded;
    }
}