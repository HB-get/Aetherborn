using UnityEngine;

namespace Aetherborn.Features.Entities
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
            _interacter.Tick(context);

            switch (action.Type)
            {
                case PlayerActionType.Attack:
                    _attacks.Tick(context, action, _attackParent);
                    break;
                case PlayerActionType.InteractionRequest:
                    _interacter.TryStartInteract(context);
                    break;
                case PlayerActionType.Interacting:
                    _interacter.Tick(context);
                    break;
            }
        }
    }
}