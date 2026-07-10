using Aetherborn.Core.Services;
using Aetherborn.Core.Utilities;
using System;
using UnityEngine;
using Aetherborn.Systems.Animation;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Initialize a character and their modules
    /// </summary>
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(PausableObject))]
    [RequireComponent(typeof(ContactResolver))]
    public abstract class CharacterInstaller<TInput, TPoses> : MonoBehaviour 
        where TInput : IInput
        where TPoses : Enum
    {
        [SerializeField] protected CharacterConfig CConfig;
        [SerializeField] protected KinematicsConfig KConfig;
        [SerializeField] protected Animator Animator;
        [SerializeField] protected PoseLibrary<TPoses> Poses;

        public IInputProvider<TInput> DecisionInputProvider { get; protected set; }
        public IBehaviourController<TInput> BehaviourController { get; protected set; }
        public IKinematicsController Kinematics { get; protected set; }
        public IActionController Actions{ get; protected set; }
        public ICharacterAnimationController Animation { get; protected set; }

        protected virtual void Awake()
        {
            InitializeComponents();
            BehaviourController = SetupController();
        }

        /// <summary>
        /// Set modules for the character
        /// </summary>
        protected abstract void InitializeComponents();

        protected virtual void Start()
        {
            if (!ValidateComponents())
            {
                return;
            }

            var root = GetComponent<CharacterRoot<TInput>>();
            var pauser = GetComponent<PausableObject>();
            var contacts = GetComponent<ContactResolver>();
            var collider = GetComponent<Collider>();
            var context = new CharacterContext(CConfig, KConfig, gameObject, transform, collider);

            root.Init(DecisionInputProvider, BehaviourController, Kinematics, Actions, Animation, contacts, context);
            pauser.Init(ServiceManager.GetService<PauseService>(), root);
            Animator.runtimeAnimatorController = null;

        }

        /// <summary>
        /// Set up the behaviour controller for the character
        /// </summary>
        protected abstract IBehaviourController<TInput> SetupController();

        /// <summary>
        /// Ensure all modules have been set correctly
        /// </summary>
        protected virtual bool ValidateComponents()
        {
            if (CConfig == null || KConfig == null)
            {
                Debug.LogError($"{name}: Config missing");
                return false;
            }
            if (Animator == null)
            {
                Debug.LogError($"{name}: Animator missing");
                return false;
            }
            if (Poses == null)
            {
                Debug.LogError($"{name}: Pose Library missing");
                return false;
            }
            if (DecisionInputProvider == null)
            {
                Debug.LogError($"{name}: No DecisionInputProvider found");
                return false;
            }
            if (BehaviourController == null)
            {
                Debug.LogError($"{name}: No BehaviourController found");
                return false;
            }
            if (Kinematics == null)
            {
                Debug.LogError($"{name}: No Kinematics found");
                return false;
            }
            if (Actions == null)
            {
                Debug.LogError($"{name}: No Actions found");
                return false;
            }
            if (Animation == null)
            {
                Debug.LogError($"{name}: No Animation found");
                return false;
            }

            return true;
        }
    }
}