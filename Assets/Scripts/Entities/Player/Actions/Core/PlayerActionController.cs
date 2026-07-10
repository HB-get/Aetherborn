using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    public class PlayerActionController : MonoBehaviour, IActionController
    {
        [SerializeField] private GameObject _attackParent;

        private AttackMotionController _attacks;
        private InteractController _interacter;

        void Awake()
        {
            if (_attackParent == null)
            {
                _attackParent = gameObject;
            }

            _attacks = new AttackMotionController();
            _interacter = new InteractController();
        }

        public void Tick(IActionContext context, ActionIntent action)
        {
            switch (action.Type)
            {
                case ActionType.Attack:
                    _attacks.Tick(context, action, _attackParent);
                    break;
                case ActionType.InteractionRequest:
                    _interacter.TryStartInteract(context);
                    break;
                default:
                    _interacter.Tick(context);
                    break;
            }
        }
    }
}