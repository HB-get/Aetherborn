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
        private Collider[] _sweepResults = new Collider[10];
        private IAttack _currentAttack;
        private float _time;

        /// <summary>
        /// Update attacks for the current frame
        /// </summary>
        public void Tick(IActionContext context, ActionIntent action, GameObject attackParent)
        {
            if (_currentAttack == null)
            {
                if (action.attack == null)
                {
                    return;
                }

                StartAttack(action.attack);
            }

            ProgressAttack(context, attackParent);
        }
        
        /// <summary>
        /// Initiate a new attack
        /// </summary>
        private void StartAttack(IAttack attack)
        {
            _currentAttack = attack;
            _currentAttack.InstanceId++;
            _time = 0f;
        }

        /// <summary>
        /// If an attack is ongoing, update its position and check if it has hit anything
        /// </summary>
        private void ProgressAttack(IActionContext context, GameObject attackParent)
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

            attackParent.transform.SetLocalPositionAndRotation(
                _currentAttack.GetWeaponLocalOffset(t), 
                _currentAttack.GetWeaponLocalRotation(t));
            
            SweepBox(
                context,
                attackParent.transform.position,
                attackParent.transform.rotation,
                _currentAttack.GetHitboxSize(t));
        }

        /// <summary>
        /// Use OverlapBox to check if the attack has hit anything and supply it to the context's contact hits
        /// </summary>
        private void SweepBox(IActionContext context, Vector3 pos, Quaternion rot, Vector3 halfExtents)
        {
            Physics.OverlapBoxNonAlloc(pos, halfExtents, _sweepResults, rot, GameLayers.PenetrationMask);
            
            Debug.DrawLine(pos, pos + rot * halfExtents, Color.red, 5f);
            
            foreach (Collider col in _sweepResults)
            {
                if (col == context.Collider)
                {
                    continue;
                }
                
                context.ContactHits.Add(new ContactHit()
                {
                    col = col,
                    point = Vector3.zero,
                    velocity = context.Forward.normalized,
                    normal = Vector3.zero,
                    type = ContactType.AttackEvent,
                    attack = _currentAttack,
                });
            }
        }
    }

}