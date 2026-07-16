using Aetherborn.Entities.Common;
using UnityEngine;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Player-specific entity controller. Replaces both PlayerRoot and PlayerInstaller.
    /// </summary>
    public class PlayerController : CharacterController<PlayerInput, PlayerPoses>
    {
        protected override void BuildKinematics()
        {
            Kinematics = new CharacterKinematics();
            Kinematics.AddModules(
                new MovementModule(),
                new LedgeModule(),
                new WallModule(),
                new GroundModule(),
                new CollisionModule(),
                new RotationModule()
            );
        }
        
        protected override void BuildAnimation()
        {
            Animation = new PlayerAnimation(Animator, Poses);
        }
        
        protected override IBehaviourController<PlayerInput> BuildBehaviour()
        {
            var reaction = SetupReactionHSM();
            var motion = SetupMotionHSM();
            var action = SetupActionHSM();
            return new PlayerBehaviourController(reaction, motion, action);
        }
        
        // --- HSM Setup (moved from PlayerInstaller) ---
        
        private StateMachine SetupReactionHSM()
        {
            var reactionRoot = new RootState();
            var noReaction = new NoReaction();
            var knockbackState = new KnockbackState();
            var reaction = new StateMachine(reactionRoot, transform);
            
            reactionRoot.Configure(reaction, null, noReaction);
            noReaction.Configure(reaction, reactionRoot, null);
            knockbackState.Configure(reaction, reactionRoot, null);
            reaction.TransitionManager.AddTransition(noReaction, knockbackState,
                (context, input, state) => input.Impulse.Power > 0);
            reaction.TransitionManager.AddTransition(knockbackState, noReaction,
                (context, input, state) => state.RequestExit);
            
            reaction.Initialize(reactionRoot);
            return reaction;
        }
        
        private StateMachine SetupMotionHSM()
        {
            var motionRoot = new RootState();
            var grounded = new Grounded();
            var airborne = new Airborne();
            var airIdle = new AirIdle();
            var airMoving = new AirMoving();
            var idle = new Idle();
            var moving = new Moving();
            var startJump = new StartJump();
            var walking = new Walking();
            var sprinting = new Sprinting();
            var motion = new StateMachine(motionRoot, transform);
            
            motionRoot.Configure(motion, null, grounded);
            grounded.Configure(motion, motionRoot, idle);
            airborne.Configure(motion, motionRoot, airIdle);
            motion.TransitionManager.AddTransition(grounded, airborne,
                (context, input, state) => !context.IsGrounded);
            motion.TransitionManager.AddTransition(airborne, grounded,
                (context, input, state) => context.IsGrounded);
            
            airIdle.Configure(motion, airborne, null);
            airMoving.Configure(motion, airborne, null);
            motion.TransitionManager.AddTransition(airIdle, airMoving,
                (context, input, state) => input.InputDirection != Vector2.zero);
            motion.TransitionManager.AddTransition(airMoving, airIdle,
                (context, input, state) => input.InputDirection == Vector2.zero);
            
            idle.Configure(motion, grounded, null);
            moving.Configure(motion, grounded, walking);
            startJump.Configure(motion, grounded, null);
            motion.TransitionManager.AddTransition(idle, moving,
                (context, input, state) => input.InputDirection != Vector2.zero);
            motion.TransitionManager.AddTransition(moving, idle,
                (context, input, state) => input.InputDirection == Vector2.zero);
            motion.TransitionManager.AddTransition(idle, startJump,
                (context, input, state) => input.JumpTrigger);
            motion.TransitionManager.AddTransition(moving, startJump,
                (context, input, state) => input.JumpTrigger);
            motion.TransitionManager.AddTransition(startJump, idle,
                (context, input, state) => !input.JumpTrigger);
            
            walking.Configure(motion, moving, null);
            sprinting.Configure(motion, moving, null);
            motion.TransitionManager.AddTransition(walking, sprinting,
                (context, input, state) => input.Sprinting);
            motion.TransitionManager.AddTransition(sprinting, walking,
                (context, input, state) => !input.Sprinting);
            
            motion.Initialize(idle);
            return motion;
        }
        
        private StateMachine SetupActionHSM()
        {
            var actionRoot = new RootState();
            var noAction = new NoAction();
            var attacking = new Attacking();
            var normalAttack = new NormalAttack();
            var interact = new Interact();
            var action = new StateMachine(actionRoot, transform);
            
            actionRoot.Configure(action, null, noAction);
            noAction.Configure(action, actionRoot, null);
            attacking.Configure(action, actionRoot, normalAttack);
            interact.Configure(action, actionRoot, null);
            action.TransitionManager.AddTransition(noAction, attacking,
                (context, input, state) => input.AttackTrigger);
            action.TransitionManager.AddTransition(noAction, interact,    
                (context, input, state) => context.InteractStatus == InteractStatus.Active);
            action.TransitionManager.AddTransition(interact, noAction,
                (context, input, state) => state.RequestExit);
            
            normalAttack.Configure(action, attacking, null);
            action.TransitionManager.AddTransition(normalAttack, noAction,
                (context, input, state) => state.RequestExit);
            
            action.Initialize(actionRoot);
            return action;
        }
        
#if UNITY_EDITOR
        [SerializeField] public string Motion = "";
        [SerializeField] public string Action = "";
        [SerializeField] public string Reaction = "";
        
        private void LateUpdate()
        {
            Motion = ((PlayerBehaviourController)BehaviourController).Motion.GetHSMStack();
            Action = ((PlayerBehaviourController)BehaviourController).Action.GetHSMStack();
            Reaction = ((PlayerBehaviourController)BehaviourController).Reaction.GetHSMStack();
        }
#endif
    }
}