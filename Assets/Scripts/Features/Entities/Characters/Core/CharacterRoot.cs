using System;
using System.Linq;
using UnityEngine;
using static UnityEditor.Timeline.TimelinePlaybackControls;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Main MonoBehaviour used by characters to orchestrate their modules
    /// </summary>
    /// <typeparam name="TInput"></typeparam>
    public abstract class CharacterRoot<TInput> : MonoBehaviour
        where TInput : IInput
    {
        protected IInputProvider<TInput> DecisionProvider;
        protected IBehaviourController<TInput> BehaviourController;
        protected IKinematicsController Kinematics;
        protected IActionController Actions;
        protected ICharacterAnimationController Animation;
        protected ContactResolver Contacts;
        [SerializeField] protected CharacterContext Context;

        /// <summary>
        /// Initialize the character's modules
        /// </summary>
        public virtual void Init(
            IInputProvider<TInput> decisionProvider,
            IBehaviourController<TInput> behaviourController,
            IKinematicsController kinematics,
            IActionController actions,
            ICharacterAnimationController animation,
            ContactResolver contactResolver,
            CharacterContext context)
        {
            DecisionProvider = decisionProvider;
            BehaviourController = behaviourController;
            Kinematics = kinematics;
            Actions = actions;
            Animation = animation;
            Contacts = contactResolver;
            Context = context;
        }
        
        public virtual void Update()
        {
            float alpha = (Time.time - Time.fixedTime) / Time.fixedDeltaTime;
            alpha = Mathf.Clamp01(alpha);

            transform.position = Context.NextPosition;// Vector3.Lerp(Context.StartPosition, Context.NextPosition, alpha);
            
            transform.rotation = Quaternion.Slerp(
                transform.rotation, Context.NextRotation, Context.KConfig.TurnFaceSpeed * Time.deltaTime);
        }

        public virtual void FixedUpdate()
        {
            FixedUpdateTick();
        }

        public virtual BehaviourFrame FixedUpdateTick()
        {
            var input = DecisionProvider.Collect();

            var frame = BehaviourController.Tick(Context, input);
            
            Kinematics.Tick(Context, frame.Motion);
            
            Actions.Tick(Context, frame.Action);

            Contacts.ProcessContacts(Context);

            Animation.Tick(Context, frame.Animation);

            Context.MotionPath.Clear();
            Context.ContactHits.Clear();

            return frame;
        }

        private void OnDrawGizmos()
        {
            if (Context?.MotionPath != null)
            {
                var i = 0;
                var colors = new Color[4] { Color.red, Color.blue, Color.green, Color.yellow };
                foreach (var segment in Context.MotionPath)
                {
                    var end = segment.Equals(Context.MotionPath.Last()) ?
                        segment.End : segment.Start + segment.Direction;
                    
                    Debug.DrawLine(segment.Start, segment.End, colors[i], 1f);
                    if (++i == 4)
                    {
                        break;
                    }
                }
            }
            Debug.DrawLine(transform.position, transform.position + Context.Velocity, Color.green);
        }
    }
}
