using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Implementation of IAttack as a scriptableobject that defines an attack
    /// </summary>
    public abstract class Attack<TAttack> : ScriptableObject, IAttack where TAttack : Enum
    {
        [SerializeField] public TAttack AttackKey;

        public int InstanceId { get; set; }

        public float WindupTime => _windupTime;
        [SerializeField] private float _windupTime;

        public float RecoverTime => _recoverTime;
        [SerializeField] private float _recoverTime;

        public float Duration => _duration;
        [SerializeField] private float _duration;

        public float Force => _force;
        [SerializeField] private float _force;

        public AnimationCurve MotionCurve { get => _motionCurve; set { _motionCurve = value; } }
        [SerializeField] private AnimationCurve _motionCurve;

        public List<ContactEffect> Effects => _effects;
        [SerializeField] private List<ContactEffect> _effects;

        public abstract Vector3 GetWeaponLocalOffset(float t);
        public abstract Quaternion GetWeaponLocalRotation(float t);

        public abstract Vector3 GetHitboxSize(float t);
    }
}