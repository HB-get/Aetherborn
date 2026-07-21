using Aetherborn.Entities.Common;
using UnityEngine;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Implementation of CharacterController for the player
    /// </summary>
    public class PlayerController : CharacterController<PlayerInput, PlayerPoses>
    {
#if UNITY_EDITOR
        public string m;
        public string a;
        public string r;

        private void LateUpdate()
        {
            string[] stacks = ((PlayerBehaviourController)BehaviourController).GetStateStacks();
            (m, a, r) = (stacks[0], stacks[1], stacks[2]);
        }
#endif
        
        protected override void BuildKinematics()
        {
            KinematicsController = new CharacterKinematics();
            KinematicsController.AddModules(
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
            AnimationController = new PlayerAnimation(animator, poses);
        }

        protected override IBehaviourController<PlayerInput> BuildBehaviour()
        {
            StateMachine reaction = SetupReactionHSM();
            StateMachine motion = SetupMotionHSM();
            StateMachine action = SetupActionHSM();
            return new PlayerBehaviourController(reaction, motion, action);
        }

        private StateMachine SetupReactionHSM()
        {
            var reactionRoot = new RootState();
            var noReaction = new NoReaction();
            var knockbackState = new KnockbackState();
            var reaction = new StateMachine(reactionRoot, transform);

            reactionRoot.Configure(reaction, null, noReaction);
            noReaction.Configure(reaction, reactionRoot, null);
            knockbackState.Configure(reaction, reactionRoot, null);
            reaction.transitionManager.AddTransition(noReaction, knockbackState,
                (context, input, state) => input.Impulse.power > 0);
            reaction.transitionManager.AddTransition(knockbackState, noReaction,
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
            motion.transitionManager.AddTransition(grounded, airborne,
                (context, input, state) => !context.IsGrounded);
            motion.transitionManager.AddTransition(airborne, grounded,
                (context, input, state) => context.IsGrounded);

            airIdle.Configure(motion, airborne, null);
            airMoving.Configure(motion, airborne, null);
            motion.transitionManager.AddTransition(airIdle, airMoving,
                (context, input, state) => input.inputDirection != Vector2.zero);
            motion.transitionManager.AddTransition(airMoving, airIdle,
                (context, input, state) => input.inputDirection == Vector2.zero);

            idle.Configure(motion, grounded, null);
            moving.Configure(motion, grounded, walking);
            startJump.Configure(motion, grounded, null);
            motion.transitionManager.AddTransition(idle, moving,
                (context, input, state) => input.inputDirection != Vector2.zero);
            motion.transitionManager.AddTransition(moving, idle,
                (context, input, state) => input.inputDirection == Vector2.zero);
            motion.transitionManager.AddTransition(idle, startJump,
                (context, input, state) => input.jumpTrigger);
            motion.transitionManager.AddTransition(moving, startJump,
                (context, input, state) => input.jumpTrigger);
            motion.transitionManager.AddTransition(startJump, idle,
                (context, input, state) => !input.jumpTrigger);

            walking.Configure(motion, moving, null);
            sprinting.Configure(motion, moving, null);
            motion.transitionManager.AddTransition(walking, sprinting,
                (context, input, state) => input.sprinting);
            motion.transitionManager.AddTransition(sprinting, walking,
                (context, input, state) => !input.sprinting);

            motion.Initialize(idle);
            return motion;
        }

        private StateMachine SetupActionHSM()
        {
            var actionRoot = new RootState();
            var noAction = new NoAction();
            var attacking = new Attacking();
            var attackStart = new AttackStart();
            var attackWindup = new AttackWindup();
            var attackProgress = new AttackProgress();
            var attackRecover = new AttackRecover();
            var interacting = new Interacting();
            var interactStart = new InteractStart();
            var interactActive = new InteractActive();
            var interactEnd = new InteractEnd();
            var action = new StateMachine(actionRoot, transform);

            actionRoot.Configure(action, null, noAction);
            
            noAction.Configure(action, actionRoot, null);
            attacking.Configure(action, actionRoot, attackStart);
            interacting.Configure(action, actionRoot, interactStart);
            action.transitionManager.AddTransition(noAction, attacking,
                (context, input, state) => input.attackTrigger);
            action.transitionManager.AddTransition(attacking, noAction,
                (context, input, state) => context.Attack == null);
            action.transitionManager.AddTransition(noAction, interacting,
                (context, input, state) => input.interactTrigger);
            action.transitionManager.AddTransition(interacting, noAction,
                (context, input, state) => !context.InteractTarget);

            attackStart.Configure(action, attacking, null);
            attackWindup.Configure(action, attacking, null);
            attackProgress.Configure(action, attacking, null);
            attackRecover.Configure(action, attacking, null);
            action.transitionManager.AddTransition(attackStart, attackWindup,
                (context, input, state) => true);
            action.transitionManager.AddTransition(attackWindup, attackProgress,
                (context, input, state) => state.RequestExit);
            action.transitionManager.AddTransition(attackProgress, attackRecover,
                (context, input, state) => state.RequestExit);
            
            interactStart.Configure(action, interacting, null);
            interactActive.Configure(action, interacting, null);
            interactEnd.Configure(action, interacting, null);
            action.transitionManager.AddTransition(interactStart, interactActive,
                (context, input, state) => context.InteractTarget);
            action.transitionManager.AddTransition(interactActive, interactEnd,
                (context, input, state) => input.interactTrigger);

            action.Initialize(actionRoot);
            return action;
        }
    }
}