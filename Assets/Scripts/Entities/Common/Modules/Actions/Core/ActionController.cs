using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Module controlling actions for a character
    /// </summary>
    public class ActionController : MonoBehaviour,  IActionController
    {
        [SerializeField] protected Transform attackParent;
        [SerializeField] protected List<Attack> attacks = new();
        
        private AttackController _attackController;
        private InteractController _interactController;

        private void Awake()
        {
            if (!attackParent)
            {
                Debug.LogError("{name} ActionController has no attack parent assigned.");
                enabled = false;
                return;
            }
            
            _attackController = new AttackController(attackParent, attacks);
            
            _interactController = new InteractController();
        }

        public void Tick(CharacterContext ctx)
        {
            _interactController.TryFindCandidate(ctx);

            switch (ctx.Frame.ActionIntent.Type)
            {
                case ActionType.AttackStart:
                case ActionType.AttackWindup:
                case ActionType.AttackProgress:
                case ActionType.AttackRecover:
                case ActionType.AttackConclude:
                    _attackController.Tick(ctx);
                    break;
                case ActionType.InteractAttempt:
                    _interactController.TryStartInteract(ctx);
                    break;
                case ActionType.InteractActive:
                    break;
                case ActionType.InteractEnd:
                    _interactController.EndInteract(ctx);
                    break;
                case ActionType.NoAction:
                    break;
                default:
                    throw new ArgumentOutOfRangeException($"{name} has unhandled ActionType {ctx.Frame.ActionIntent.Type}.");
            }
        }
    }
}