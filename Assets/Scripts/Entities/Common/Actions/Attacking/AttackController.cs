using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Aetherborn.Core.Constants;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Controls character attacks
    /// </summary>
    public class AttackController : MonoBehaviour
    {
        [SerializeField] private GameObject attackParent;
        [SerializeField] private List<Attack> attacks = new();
        private readonly Dictionary<AttackKey, IAttack> _attackDictionary = new();
        
        private readonly Collider[] _sweepResults = new Collider[10];

        private void Awake()
        {
            if (!attackParent)
            {
                Debug.LogError($"{name} has no assigned attack parent.");
                gameObject.SetActive(false);
            }
            
            foreach (Attack attack in attacks)
            {
                _attackDictionary[attack.Key] = attack;
            }
        }

        /// <summary>
        /// Update attacks for the current frame
        /// </summary>
        [SuppressMessage("ReSharper", "SwitchStatementHandlesSomeKnownEnumValuesWithDefault")]
        public void Tick(IActionContext context, ActionIntent action)
        {
            switch (action.type)
            {
                case ActionType.AttackStart:
                    StartAttack(context, action.attack);
                    break;
                case ActionType.AttackWindup:
                    WindupAttack(context, action.progress);
                    break;
                case ActionType.AttackProgress:
                    ProgressAttack(context, action.progress);
                    break;
                case ActionType.AttackRecover:
                    RecoverAttack(context, action.progress);
                    break;
                case ActionType.AttackConclude:
                    ConcludeAttack(context);
                    break;
                default:
                    return;
            }
        }
        
        /// <summary>
        /// Initiate a new attack
        /// </summary>
        private void StartAttack(IActionContext context, AttackKey attack)
        {
            context.Attack = _attackDictionary.GetValueOrDefault(attack);
            if (context.Attack == null)
            {
                Debug.LogError($"{name} has attempted a nonexistent attack {attack}.");
                return;
            }
            context.Attack.InstanceId++;
        }

        /// <summary>
        /// Progress the attack windup
        /// </summary>
        private void WindupAttack(IActionContext context, float progress)
        {
            
        }
        
        /// <summary>
        /// Progress the attack recover
        /// </summary>
        private void RecoverAttack(IActionContext context, float progress)
        {
            
        }

        /// <summary>
        /// Conclude the active attack
        /// </summary>
        private void ConcludeAttack(IActionContext context)
        {
            context.Attack = null;
        }

        /// <summary>
        /// If an attack is ongoing, update its position and check if it has hit anything
        /// </summary>
        private void ProgressAttack(IActionContext context, float progress)
        {
            attackParent.transform.SetLocalPositionAndRotation(
                context.Attack.GetWeaponLocalOffset(progress), 
                context.Attack.GetWeaponLocalRotation(progress));
            
            SweepBox(
                context,
                attackParent.transform.position,
                attackParent.transform.rotation,
                context.Attack.GetHitboxSize(progress));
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
                
                context.ContactHits.Add(new ContactHit
                {
                    col = col,
                    point = Vector3.zero,
                    velocity = context.Forward.normalized,
                    normal = Vector3.zero,
                    type = ContactType.AttackEvent,
                    attack = context.Attack,
                });
            }
        }
    }

}