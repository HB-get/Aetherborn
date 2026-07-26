using Aetherborn.Entities.Common;
using UnityEngine;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Implementation of CharacterController for the player
    /// </summary>
    public class PlayerController : CharacterController<PlayerInput>
    {
        protected override IKinematicsController BuildKinematics()
        {
            return new CharacterKinematics(
                new MovementModule(),
                new LedgeModule(),
                new WallModule(),
                new GroundModule(),
                new CollisionModule(),
                new RotationModule()
            );
        }

        protected override IBehaviourController<PlayerInput> BuildBehaviour(CharacterContext ctx)
        {
            PlayerInput dummyInput = new ();
            StateMachine<PlayerInput> reaction = SetupReactionHSM(ctx, dummyInput);
            StateMachine<PlayerInput> motion = SetupMotionHSM(ctx, dummyInput);
            StateMachine<PlayerInput> action = SetupActionHSM(ctx, dummyInput);
            return new PlayerBehaviourController(reaction, motion, action);
        }

        private StateMachine<PlayerInput> SetupReactionHSM(CharacterContext context, PlayerInput inp)
        {
            var reactionRoot = new PlayerRootState();
            var noReaction = new NoReaction();
            var knockbackState = new KnockbackState();
            StateMachine<PlayerInput> reaction = new (reactionRoot);

            reactionRoot.Configure(null, noReaction);
            noReaction.Configure(reactionRoot, null);
            knockbackState.Configure(reactionRoot, null);
            reaction.transitionManager.AddTransition(noReaction, knockbackState,
                (ctx, input, state) => input.Impulse.power > 0);
            reaction.transitionManager.AddTransition(knockbackState, noReaction,
                (ctx, input, state) => state.RequestExit);

            reaction.Initialize(context, inp, reactionRoot);
            return reaction;
        }

        private StateMachine<PlayerInput> SetupMotionHSM(CharacterContext context, PlayerInput inp)
        {
            var motionRoot = new PlayerRootState();
            var grounded = new Grounded();
            var airborne = new Airborne();
            var airIdle = new AirIdle();
            var airMoving = new AirMoving();
            var idle = new Idle();
            var moving = new Moving();
            var startJump = new StartJump();
            var walking = new Walking();
            var sprinting = new Sprinting();
            StateMachine<PlayerInput> motion = new (motionRoot);

            motionRoot.Configure(null, grounded);
            grounded.Configure(motionRoot, idle);
            airborne.Configure(motionRoot, airIdle);
            motion.transitionManager.AddTransition(grounded, airborne,
                (ctx, input, state) => !ctx.Status.IsGrounded);
            motion.transitionManager.AddTransition(airborne, grounded,
                (ctx, input, state) => ctx.Status.IsGrounded);

            airIdle.Configure(airborne, null);
            airMoving.Configure(airborne, null);
            motion.transitionManager.AddTransition(airIdle, airMoving,
                (ctx, input, state) => input.inputDirection != Vector2.zero);
            motion.transitionManager.AddTransition(airMoving, airIdle,
                (ctx, input, state) => input.inputDirection == Vector2.zero);

            idle.Configure(grounded, null);
            moving.Configure(grounded, walking);
            startJump.Configure(grounded, null);
            motion.transitionManager.AddTransition(idle, moving,
                (ctx, input, state) => input.inputDirection != Vector2.zero);
            motion.transitionManager.AddTransition(moving, idle,
                (ctx, input, state) => input.inputDirection == Vector2.zero);
            motion.transitionManager.AddTransition(idle, startJump,
                (ctx, input, state) => input.jumpTrigger);
            motion.transitionManager.AddTransition(moving, startJump,
                (ctx, input, state) => input.jumpTrigger);
            motion.transitionManager.AddTransition(startJump, idle,
                (ctx, input, state) => !input.jumpTrigger);

            walking.Configure(moving, null);
            sprinting.Configure(moving, null);
            motion.transitionManager.AddTransition(walking, sprinting,
                (ctx, input, state) => input.sprinting);
            motion.transitionManager.AddTransition(sprinting, walking,
                (ctx, input, state) => !input.sprinting);

            motion.Initialize(context, inp, idle);
            return motion;
        }

        private StateMachine<PlayerInput> SetupActionHSM(CharacterContext context, PlayerInput inp)
        {
            var actionRoot = new PlayerRootState();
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
            StateMachine<PlayerInput> action = new (actionRoot);

            actionRoot.Configure(null, noAction);
            
            noAction.Configure(actionRoot, null);
            attacking.Configure(actionRoot, attackStart);
            interacting.Configure(actionRoot, interactStart);
            action.transitionManager.AddTransition(noAction, attacking,
                (ctx, input, state) => input.attackTrigger);
            action.transitionManager.AddTransition(attacking, noAction,
                (ctx, input, state) => ctx.Status.Attack == null);
            action.transitionManager.AddTransition(noAction, interacting,
                (ctx, input, state) => input.interactTrigger);
            action.transitionManager.AddTransition(interacting, noAction,
                (ctx, input, state) => !ctx.Status.InteractTarget);

            attackStart.Configure(attacking, null);
            attackWindup.Configure(attacking, null);
            attackProgress.Configure(attacking, null);
            attackRecover.Configure(attacking, null);
            action.transitionManager.AddTransition(attackStart, attackWindup,
                (ctx, input, state) => state.RequestExit);
            action.transitionManager.AddTransition(attackWindup, attackProgress,
                (ctx, input, state) => state.RequestExit);
            action.transitionManager.AddTransition(attackProgress, attackRecover,
                (ctx, input, state) => state.RequestExit);
            
            interactStart.Configure(interacting, null);
            interactActive.Configure(interacting, null);
            interactEnd.Configure(interacting, null);
            action.transitionManager.AddTransition(interactStart, interactActive,
                (ctx, input, state) => ctx.Status.InteractTarget);
            action.transitionManager.AddTransition(interactActive, interactEnd,
                (ctx, input, state) => input.interactTrigger);

            action.Initialize(context, inp, actionRoot);
            return action;
        }
    }
}