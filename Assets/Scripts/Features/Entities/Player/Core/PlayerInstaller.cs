using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Implementation of CharacterInstaller used for the player
    /// </summary>
    [RequireComponent(typeof(PlayerRoot))]
    [RequireComponent(typeof(PlayerInputProvider))]
    [RequireComponent(typeof(PlayerActionController))]
    public sealed class PlayerInstaller : CharacterInstaller<PlayerInput, PlayerPoses>
    {
        protected override void InitializeComponents()
        {
            DecisionInputProvider = GetComponent<PlayerInputProvider>();

            Kinematics = new CharacterKinematics();
            Kinematics.AddModule(new MovementModule());
            Kinematics.AddModule(new LedgeModule());
            Kinematics.AddModule(new WallModule());
            Kinematics.AddModule(new GroundModule());
            Kinematics.AddModule(new CollisionModule());
            Kinematics.AddModule(new RotationModule());

            Actions = GetComponent<IActionController>();
            Animation = new PlayerAnimation(Animator, Poses);
        }

        protected override IBehaviourController<PlayerInput> SetupController()
        {
            var reaction = SetupReactionHSM();
            var motion = SetupMotionHSM();
            var action = SetupActionHSM();

            return new PlayerBehaviourController(reaction, motion, action);
        }

        private StateMachine SetupReactionHSM()
        {
            // Reaction
            var reactionRoot = new RootState();
            var noReaction = new NoReaction();
            var knockbackState = new KnockbackState();

            var reaction = new StateMachine(reactionRoot, CConfig, transform);

            // Root
            reactionRoot.Configure(reaction, null, noReaction);

            // Layer 1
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
            // Motion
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

            var motion = new StateMachine(motionRoot, CConfig, transform);

            // Root
            motionRoot.Configure(motion, null, grounded);

            // Layer 1
            grounded.Configure(motion, motionRoot, idle);
            airborne.Configure(motion, motionRoot, airIdle);
            motion.TransitionManager.AddTransition(grounded, airborne,
                (context, input, state) => !context.IsGrounded);
            motion.TransitionManager.AddTransition(airborne, grounded,
                (context, input, state) => context.IsGrounded);

            // Layer 2
            // airborne
            airIdle.Configure(motion, airborne, null);
            airMoving.Configure(motion, airborne, null);
            motion.TransitionManager.AddTransition(airIdle, airMoving,
                (context, input, state) => input.InputDirection != Vector2.zero);
            motion.TransitionManager.AddTransition(airMoving, airIdle,
                (context, input, state) => input.InputDirection == Vector2.zero);

            // grounded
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

            // Layer 3
            // moving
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
            // Action
            var actionRoot = new RootState();
            var noAction = new NoAction();
            var attacking = new Attacking();
            var normalAttack = new NormalAttack();
            var interact = new Interact();

            var action = new StateMachine(actionRoot, CConfig, transform);

            // Root
            actionRoot.Configure(action, null, noAction);

            // Layer 1
            noAction.Configure(action, actionRoot, null);
            attacking.Configure(action, actionRoot, normalAttack);
            interact.Configure(action, actionRoot, null);
            action.TransitionManager.AddTransition(noAction, attacking,
                (context, input, state) => input.AttackTrigger);
            action.TransitionManager.AddTransition(noAction, interact,    
                (context, input, state) => context.InteractStatus == InteractStatus.Active);
            action.TransitionManager.AddTransition(interact, noAction,
                (context, input, state) => state.RequestExit);

            // Layer 2
            normalAttack.Configure(action, attacking, null);
            action.TransitionManager.AddTransition(normalAttack, noAction,
                (context, input, state) => state.RequestExit);

            action.Initialize(actionRoot);
            return action;
        }
    }
}