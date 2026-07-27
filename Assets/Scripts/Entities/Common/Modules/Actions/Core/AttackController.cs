using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Aetherborn.Core.Constants;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Controls character attacks
    /// </summary>
    public class AttackController
    {
        private readonly Collider[] _sweepResults = new Collider[10];
        private readonly Dictionary<AttackKey, IAttack> _attackDictionary = new ();
        private readonly Transform _attackParent;

        public AttackController(Transform attackParent, IEnumerable<IAttack> attackList)
        {
            _attackParent = attackParent;
            foreach (IAttack attack in attackList)
            {
                _attackDictionary[attack.Key] = attack;
            }
        }

        /// <summary>
        /// Update attacks for the current frame
        /// </summary>
        [SuppressMessage("ReSharper", "SwitchStatementHandlesSomeKnownEnumValuesWithDefault")]
        public void Tick(CharacterContext ctx)
        {
            switch (ctx.Frame.ActionIntent.Type)
            {
                case ActionType.AttackStart:
                    StartAttack(ctx);
                    break;
                case ActionType.AttackWindup:
                    WindupAttack(ctx);
                    break;
                case ActionType.AttackProgress:
                    ProgressAttack(ctx);
                    break;
                case ActionType.AttackRecover:
                    RecoverAttack(ctx);
                    break;
                case ActionType.AttackConclude:
                    ConcludeAttack(ctx);
                    break;
                default:
                    return;
            }
        }
        
        /// <summary>
        /// Initiate a new attack
        /// </summary>
        private void StartAttack(CharacterContext ctx)
        {
            ctx.Status.Attack = _attackDictionary.GetValueOrDefault(
                ctx.Frame.ActionIntent.Attack);
            if (ctx.Status.Attack == null)
            {
                Debug.LogError($"Attempted a nonexistent attack {ctx.Frame.ActionIntent.Attack}.");
                return;
            }
            ctx.Status.Attack.InstanceId++;
        }

        /// <summary>
        /// Progress the attack windup
        /// </summary>
        private void WindupAttack(CharacterContext ctx)
        {
            
        }
        
        /// <summary>
        /// Progress the attack recover
        /// </summary>
        private void RecoverAttack(CharacterContext ctx)
        {
            
        }

        /// <summary>
        /// Conclude the active attack
        /// </summary>
        private void ConcludeAttack(CharacterContext ctx)
        {
            ctx.Status.Attack = null;
        }

        /// <summary>
        /// If an attack is ongoing, update its position and check if it has hit anything
        /// </summary>
        private void ProgressAttack(CharacterContext ctx)
        {
            _attackParent.transform.SetLocalPositionAndRotation(
                ctx.Status.Attack.GetWeaponLocalOffset(ctx.Frame.ActionIntent.Progress), 
                ctx.Status.Attack.GetWeaponLocalRotation(ctx.Frame.ActionIntent.Progress));
            
            SweepBox(
                ctx,
                _attackParent.transform.position,
                _attackParent.transform.rotation,
                ctx.Status.Attack.GetHitboxSize(ctx.Frame.ActionIntent.Progress));
        }

        /// <summary>
        /// Use OverlapBox to check if the attack has hit anything and supply it to the ctx's contact hits
        /// </summary>
        private void SweepBox(CharacterContext ctx, Vector3 pos, Quaternion rot, Vector3 halfExtents)
        {
            Physics.OverlapBoxNonAlloc(pos, halfExtents, _sweepResults, rot, GameLayers.PenetrationMask);
            
            Debug.DrawLine(pos, pos + rot * halfExtents, Color.red, 5f);
            
            foreach (Collider col in _sweepResults)
            {
                if (col == ctx.Collider)
                {
                    continue;
                }
                
                ctx.Frame.ContactHits.Add(new ContactHit
                {
                    Col = col,
                    Point = Vector3.zero,
                    Velocity = ctx.Status.Forward.normalized,
                    Normal = Vector3.zero,
                    Type = ContactType.AttackEvent,
                    Attack = ctx.Status.Attack,
                });
            }
        }
    }

}