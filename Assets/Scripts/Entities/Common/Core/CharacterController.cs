using Aetherborn.Core.Utilities;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Abstract parent for all kinematic entities
    /// </summary>
    [RequireComponent(typeof(IInputProvider<IInput>))]
    [RequireComponent(typeof(IActionController))]
    [RequireComponent(typeof(ICharacterAnimationController))]
    [RequireComponent(typeof(IContactResolver))]
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(PausableObject))]
    public abstract class CharacterController<TInput> : MonoBehaviour 
        where TInput : IInput
    {
        [Header("Config")]
        [SerializeField] private CharacterConfig config;
        
        // Module interfaces
        private IInputProvider<TInput> _inputProvider;
        private IBehaviourController<TInput> _behaviourController;
        private IKinematicsController _kinematicsController;
        private IActionController _actionController;
        private ICharacterAnimationController _animationController;
        private IContactResolver _contactResolver;
        
        private CharacterContext _ctx;
        
#if UNITY_EDITOR
        public string m;
        public string a;
        public string r;

        private void LateUpdate()
        {
            string[] stacks = ((BehaviourController<TInput>)_behaviourController).GetStateStacks();
            (m, a, r) = (stacks[0], stacks[1], stacks[2]);
        }
#endif
        
        protected virtual void Awake()
        {   
            _ctx = new CharacterContext(config, gameObject, transform, GetComponent<Collider>());
            
            _inputProvider = GetComponent<IInputProvider<TInput>>();
            _behaviourController = BuildBehaviour(_ctx);
            _kinematicsController = BuildKinematics();
            _actionController = GetComponent<IActionController>();
            _animationController = GetComponent<ICharacterAnimationController>();
            _contactResolver =  GetComponent<IContactResolver>();

            if (Validate())
            {
                return;
            }

            gameObject.SetActive(false);
        }
        
        /// <summary>
        /// Create the behaviour controller. Must be implemented by subclasses.
        /// </summary>
        protected abstract IBehaviourController<TInput> BuildBehaviour(CharacterContext ctx);

        /// <summary>
        /// Configure kinematics modules. Must be implemented by subclasses.
        /// </summary>
        protected abstract IKinematicsController BuildKinematics();
        
        /// <summary>
        /// Validate that all required modules are configured.
        /// </summary>
        protected virtual bool Validate()
        {
            if (!config)
            {
                Debug.LogError($"{name}: No config found.", this);
                return false;
            }
            if (_inputProvider == null)
            {
                Debug.LogError($"{name}: No IInputProvider<{typeof(TInput).Name}> found. Add an input provider component.", this);
                return false;
            }
            if (_behaviourController == null)
            {
                Debug.LogError($"{name}: No BehaviourController found. Override BuildBehaviour().", this);
                return false;
            }
            if (_kinematicsController == null)
            {
                Debug.LogError($"{name}: No KinematicsController found.", this);
                return false;
            }
            if (_actionController == null)
            {
                Debug.LogError($"{name}: No Actions found.", this);
                return false;
            }
            if (_animationController == null)
            {
                Debug.LogError($"{name}: No Data Controller found.", this);
                return false;
            }
            // ReSharper disable once InvertIf
            if (_contactResolver == null)
            {
                Debug.LogError($"{name}: No contacts found.", this);
                return false;
            }
            return true;
        }

        private void FixedUpdate()
        {
            TInput input = _inputProvider.Collect();
            _behaviourController.Tick(_ctx, input);
            _kinematicsController.Tick(_ctx);
            _actionController.Tick(_ctx);
            _contactResolver.ProcessContacts(_ctx);
            _animationController.Tick(_ctx);
            
            transform.SetPositionAndRotation(_ctx.Frame.NextPosition, Quaternion.Slerp(
                transform.rotation, _ctx.Frame.NextRotation,
                _ctx.Config.TurnFaceSpeed * Time.fixedDeltaTime));

            _ctx.FrameReset();
        }
    }
}