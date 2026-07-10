using Aetherborn.Core.Constants;
using UnityEngine;
using System;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Controls character attacks
    /// </summary>
    public class AttackMotionController
    {
        private IAttack _currentAttack;
        private float _time;

        /// <summary>
        /// Initiate a new attack
        /// </summary>
        public void StartAttack(IAttack attack)
        {
            _currentAttack = attack;
            _currentAttack.InstanceId++;
            _time = 0f;
        }

        /// <summary>
        /// Update attacks for the current frame
        /// </summary>
        public void Tick(IActionContext context, ActionIntent action, GameObject attackParent)
        {
            if (_currentAttack == null)
            {
                if (action.Attack == null)
                {
                    return;
                }

                StartAttack(action.Attack);
            }

            ProgressAttack(context, attackParent);
        }
        
        /// <summary>
        /// If an attack is ongoing, update its position and check if it has hit anything
        /// </summary>
        public void ProgressAttack(IActionContext context, GameObject attackParent)
        {
            _time += Time.deltaTime;
            if (_currentAttack.Duration <= 0)
            {
                _currentAttack = null;
                return;
            }
            
            float t = Mathf.Clamp01(_time / _currentAttack.Duration);

            if (t >= 1)
            {
                _currentAttack = null;
                return;
            }

            attackParent.transform.localPosition = _currentAttack.GetWeaponLocalOffset(t);
            attackParent.transform.localRotation = _currentAttack.GetWeaponLocalRotation(t);

            SweepBox(
                context,
                attackParent.transform.position,
                attackParent.transform.rotation,
                _currentAttack.GetHitboxSize(t));
        }

        /// <summary>
        /// Use OverlapBox to check if the attack has hit anything and supply it to the context's contact hits
        /// </summary>
        public void SweepBox(IActionContext context, Vector3 pos, Quaternion rot, Vector3 halfExtents)
        {
            var cols = Physics.OverlapBox(pos, halfExtents, rot, GameLayers.PenetrationMask);
            
            Debug.DrawLine(pos, pos + rot * halfExtents, Color.red, 5f);
            
            foreach (var col in cols)
            {
                if (col == context.Collider)
                {
                    continue;
                }

                context.ContactHits.Add(new ContactHit()
                {
                    Col = col,
                    Point = Vector3.zero,
                    Velocity = context.Forward * _currentAttack.Force,
                    Normal = Vector3.zero,
                    Type = ContactType.AttackEvent,
                    Attack = _currentAttack,
                });
            }
        }
    }

}