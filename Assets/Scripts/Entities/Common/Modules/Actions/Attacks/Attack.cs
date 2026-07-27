using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Implementation of IAttack as a scriptableobject that defines an attack
    /// </summary>
    public abstract class Attack : ScriptableObject, IAttack
    {
        private static int _nextId;
        public int InstanceId { get; set; }

        protected Attack()
        {
            InstanceId = _nextId++;
        }
        
        [field: SerializeField] public AttackKey Key { get; private set; }

        [field: SerializeField] public float WindupTime { get; private set; }

        [field: SerializeField] public float RecoverTime { get; private set; }

        [field: SerializeField] public float Duration { get; private set; }

        [field: SerializeField] public AnimationCurve MotionCurve { get; private set; }

        [field: SerializeField] public List<ContactEffect> Effects { get; private set; }
        
        public abstract Vector3 GetWeaponLocalOffset(float t);
        
        public abstract Quaternion GetWeaponLocalRotation(float t);

        public abstract Vector3 GetHitboxSize(float t);
    }
}