using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    public class PlayerActionController : MonoBehaviour, IActionController
    {
        [SerializeField] private GameObject attackParent;

        private AttackMotionController _attacks;
        private InteractController _interacter;

        private void Awake()
        {
            if (!attackParent)
            {
                attackParent = gameObject;
            }

            _attacks = new AttackMotionController();
            _interacter = new InteractController();
        }

        public void Tick(IActionContext context, ActionIntent action)
        {
            switch (action.type)
            {
                case ActionType.Attack:
                    _attacks.Tick(context, action, attackParent);
                    break;
                case ActionType.InteractionRequest:
                    _interacter.TryStartInteract(context);
                    break;
                case ActionType.None:
                case ActionType.Interacting:
                default:
                    _interacter.Tick(context);
                    break;
            }
        }
    }
}