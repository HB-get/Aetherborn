using System;
using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    public class PlayerActionController : MonoBehaviour, IActionController
    {
        private AttackController _attackController;
        private InteractController _interactController;

        private void Awake()
        {
            _attackController = GetComponent<AttackController>();
            if (!_attackController)
            {
                Debug.Log($"{name} has no AttackController.");
                gameObject.SetActive(false);
                return;
            }
            
            _interactController = new InteractController();
        }

        public void Tick(IActionContext context, ActionIntent action)
        {
            _interactController.TryFindCandidate(context);
            
            switch (action.type)
            {
                case ActionType.AttackStart:
                case ActionType.AttackWindup:
                case ActionType.AttackProgress:
                case ActionType.AttackRecover:
                case ActionType.AttackConclude:
                    _attackController.Tick(context, action);
                    break;
                case ActionType.InteractAttempt:
                    _interactController.TryStartInteract(context);
                    break;
                case ActionType.InteractActive:
                    break;
                case ActionType.InteractEnd:
                    _interactController.EndInteract(context);
                    break;
                case ActionType.NoAction:
                    break;
                default:
                    throw new ArgumentOutOfRangeException($"{name} has unhandled ActionType {action.type}.");
            }
        }
    }
}