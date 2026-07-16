using Aetherborn.Core.Services;
using Aetherborn.Core.Utilities;
using Aetherborn.Systems.Animation;
using System;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Abstract parent for all kinematic entities
    /// </summary>
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(ContactResolver))]
    [RequireComponent(typeof(PausableObject))]
    public abstract class CharacterController<TInput, TPoses> : MonoBehaviour 
        where TInput : IInput 
        where TPoses : Enum
    {
        [Header("Config")]
        [SerializeField] protected CharacterConfig CConfig;
        [SerializeField] protected KinematicsConfig KConfig;
        [SerializeField] private CharacterProfile Profile;
        
        [Header("References")]
        [SerializeField] protected Animator Animator;
        [SerializeField] protected PoseLibrary<TPoses> Poses;
        
        // Module interfaces
        public IInputProvider<TInput> InputProvider { get; protected set; }
        public IBehaviourController<TInput> BehaviourController { get; protected set; }
        public IKinematicsController Kinematics { get; protected set; }
        public IActionController Actions { get; protected set; }
        public ICharacterAnimationController Animation { get; protected set; }
        
        protected ContactResolver Contacts;
        protected PausableObject Pauser;
        public CharacterContext Context { get; protected set; }
        
        protected virtual void Awake()
        {
            // Apply profile values if assigned
            if (Profile != null)
            {
                if (CConfig == null) CConfig = Profile.CharacterConfig;
                if (KConfig == null) KConfig = Profile.KinematicsConfig;
            }
            
            // Core components
            Contacts = GetComponent<ContactResolver>();
            Pauser = GetComponent<PausableObject>();
            
            // Auto-discover optional components
            if (Animator == null) Animator = GetComponent<Animator>();
            if (Poses == null) Poses = GetComponent<PoseLibrary<TPoses>>();
            
            // Input provider (required)
            InputProvider = GetComponent<IInputProvider<TInput>>();
            
            // Actions (optional — some entities have no actions)
            Actions = GetComponent<IActionController>();
            
            // Pluggable modules
            BuildKinematics();
            BuildAnimation();
            BehaviourController = BuildBehaviour();
            
            // Context
            var col = GetComponent<Collider>();
            Context = new CharacterContext(CConfig, KConfig, gameObject, transform, col);
            
            // Pause registration
            Pauser.Init(ServiceManager.GetService<PauseService>(), this);
            
            // Clear animator controller (matches original behaviour)
            if (Animator != null)
            {
                Animator.runtimeAnimatorController = null;
            }
            
            if (!Validate())
            {
                enabled = false;
            }
        }
        
        /// <summary>
        /// Configure kinematics modules. Override to add custom modules.
        /// </summary>
        protected virtual void BuildKinematics()
        {
            Kinematics = new CharacterKinematics();
        }
        
        /// <summary>
        /// Configure animation controller. Override to set up poses/animation.
        /// </summary>
        protected virtual void BuildAnimation()
        {
            // Default: no animation
        }
        
        /// <summary>
        /// Create the behaviour controller. Must be implemented by subclasses.
        /// </summary>
        protected abstract IBehaviourController<TInput> BuildBehaviour();
        
        /// <summary>
        /// Validate that all required modules are configured.
        /// </summary>
        protected virtual bool Validate()
        {
            if (CConfig == null || KConfig == null)
            {
                Debug.LogError($"{name}: Config missing. Assign CharacterConfig and KinematicsConfig.", this);
                return false;
            }
            if (InputProvider == null)
            {
                Debug.LogError($"{name}: No IInputProvider<{typeof(TInput).Name}> found. Add an input provider component.", this);
                return false;
            }
            if (BehaviourController == null)
            {
                Debug.LogError($"{name}: No BehaviourController found. Override BuildBehaviour().", this);
                return false;
            }
            if (Kinematics == null)
            {
                Debug.LogError($"{name}: No Kinematics found.", this);
                return false;
            }
            
            return true;
        }
        
        private void FixedUpdate()
        {
            if (!enabled || Context == null)
            {
                return;
            }
            
            var input = InputProvider.Collect();
            var frame = BehaviourController.Tick(Context, input);
            Kinematics.Tick(Context, frame.Motion);
            
            if (Actions != null)
            {
                Actions.Tick(Context, frame.Action);
            }
            
            Contacts.ProcessContacts(Context);
            
            if (Animation != null)
            {
                Animation.Tick(Context, frame.Animation);
            }
            
            Context.MotionPath.Clear();
            Context.ContactHits.Clear();
        }
        
        private void Update()
        {
            if (Context == null) return;
            
            float alpha = (Time.time - Time.fixedTime) / Time.fixedDeltaTime;
            alpha = Mathf.Clamp01(alpha);
            
            transform.position = Context.NextPosition;
            transform.rotation = Quaternion.Slerp(
                transform.rotation, Context.NextRotation, 
                Context.KConfig.TurnFaceSpeed * Time.deltaTime);
        }
    }
}