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
        [SerializeField] private CharacterProfile profile;
        
        [Header("References")]
        [SerializeField] protected Animator animator;
        [SerializeField] protected PoseLibrary<TPoses> poses;
        
        // Module interfaces
        // ReSharper disable once MemberCanBePrivate.Global
        protected IInputProvider<TInput> InputProvider { get; set; }
        protected IBehaviourController<TInput> BehaviourController { get; private set; }
        protected IKinematicsController KinematicsController { get; set; }
        // ReSharper disable once MemberCanBePrivate.Global
        protected IActionController Actions { get; set; }
        protected ICharacterAnimationController AnimationController { get; set; }
        
        // ReSharper disable once MemberCanBePrivate.Global
        protected ContactResolver Contacts { get; set; }
        // ReSharper disable once MemberCanBePrivate.Global
        protected PausableObject Pauser { get; set; }
        // ReSharper disable once MemberCanBePrivate.Global
        protected CharacterContext Context { get; set; }
        
        protected virtual void Awake()
        {
            // Core components
            Contacts = GetComponent<ContactResolver>();
            Pauser = GetComponent<PausableObject>();
            
            // Auto-discover optional components
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }

            if (poses == null)
            {
                poses = GetComponent<PoseLibrary<TPoses>>();
            }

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
            if (profile != null)
            {
                Context = new CharacterContext(
                    profile.characterConfig, profile.kinematicsConfig, gameObject, transform, col);
            }

            Pauser.Init(ServiceManager.GetService<PauseService>(), this);
            
            if (animator != null)
            {
                animator.runtimeAnimatorController = null;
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
            KinematicsController = new CharacterKinematics();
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
            if (profile == null)
            {
                Debug.LogError($"{name}: Profile missing.", this);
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
            // ReSharper disable once InvertIf
            if (KinematicsController == null)
            {
                Debug.LogError($"{name}: No KinematicsController found.", this);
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
            
            TInput input = InputProvider.Collect();
            BehaviourFrame frame = BehaviourController.Tick(Context, input);
            KinematicsController.Tick(Context, frame.motion);

            Actions?.Tick(Context, frame.action);

            Contacts.ProcessContacts(Context);

            AnimationController?.Tick(Context, frame.animation);

            Context.MotionPath.Clear();
            Context.ContactHits.Clear();
        }
        
        private void Update()
        {
            if (Context == null)
            {
                return;
            }

            //float alpha = Mathf.Clamp01(Time.time - Time.fixedTime) / Time.deltaTime;
            
            transform.SetPositionAndRotation(Context.NextPosition, Quaternion.Slerp(
                transform.rotation, Context.NextRotation, 
                Context.KConfig.turnFaceSpeed * Time.deltaTime));
        }
    }
}