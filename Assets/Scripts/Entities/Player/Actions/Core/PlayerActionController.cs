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
            switch (action.type)
            {
                case ActionType.AttackStart:
                case ActionType.AttackWindup:
                case ActionType.AttackProgress:
                case ActionType.AttackRecover:
                case ActionType.AttackConclude:
                    _attackController.Tick(context, action);
                    break;
                case ActionType.InteractionRequest:
                    _interactController.TryStartInteract(context);
                    break;
                case ActionType.NoAction:
                case ActionType.Interacting:
                default:
                    _interactController.Tick(context);
                    break;
            }
        }
    }
}