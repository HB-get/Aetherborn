using System;
using UnityEngine;
using Aetherborn.Entities.Common;
using Aetherborn.Systems.Animation;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Controls animation for the Player
    /// </summary>
    public class PlayerAnimation : CharacterAnimationController<PlayerPoses>, ICharacterAnimationController
    {
        private LocomotionState _locomotion;

        public PlayerAnimation(Animator animator, PoseLibrary<PlayerPoses> poseLibrary) 
            : base(animator, poseLibrary) { }

        protected override void SolvePose(IAnimationContext context, AnimationIntent intent)
        {
            SolveLocomotion(context, intent);
            //SolveJump(context, intent);
            SolveAttack(context, intent);
            //Debug.Log($"{Layers[0].Current} -> {Layers[0].Target}");
        }
        
        private void SolveLocomotion(IAnimationContext context, AnimationIntent intent)
        {
            UpdateLocomotionType(intent);

            switch (_locomotion.locomotionType)
            {
                case LocomotionType.Idle:
                {
                    UpdateIdlePhase();
                    AnimationClip clip = (int)_locomotion.phase == 0 ?
                        poseLibrary.Get(PlayerPoses.Idle).pose :
                        poseLibrary.Get(PlayerPoses.Idle2).pose;

                    SetLayerTarget(0, clip, CurveLibrary.Instance.linear);
                    break;
                }
                case LocomotionType.Walk:
                {
                    UpdateStridePhase(context.HVelocity.magnitude, context.IsGrounded, intent.locomotionSpeed);

                    AnimationClip clip = (int)_locomotion.phase switch
                    {
                        0 => poseLibrary.Get(PlayerPoses.Walk1).pose,
                        1 => poseLibrary.Get(PlayerPoses.Walk2).pose,
                        2 => poseLibrary.Get(PlayerPoses.Walk3).pose,
                        3 => poseLibrary.Get(PlayerPoses.Walk4).pose,
                        _ => throw new ArgumentOutOfRangeException(),
                    };

                    SetLayerTarget(0, clip, CurveLibrary.Instance.linear);
                    break;
                }
                case LocomotionType.Air:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void UpdateLocomotionType(AnimationIntent intent)
        {
            _locomotion.speed = intent.locomotionSpeed;

            LocomotionType newType = _locomotion.speed == 0 ? LocomotionType.Idle : LocomotionType.Walk;

            if (_locomotion.locomotionType == newType)
            {
                return;
            }

            _locomotion.locomotionType = newType;
            _locomotion.phase = 0;
        }

        private void UpdateIdlePhase()
        {
            const float frequency = 3f;
            
            float increment = Time.deltaTime * frequency;

            _locomotion.phase += increment;
            if (_locomotion.phase > 2)
            {
                _locomotion.phase -= 2;
            }

            UpdateT(0, increment);
        }

        private void UpdateStridePhase(float speed, bool grounded, float maxRunSpeed)
        {
            float frequency = Mathf.Lerp(2f, 4f, speed / maxRunSpeed);
            float increment = Time.deltaTime * frequency;

            _locomotion.phase += increment;
            if (_locomotion.phase > 4)
            {
                _locomotion.phase -= 4;
            }

            UpdateT(0, increment);
        }


        private void SolveJump(IAnimationContext context, AnimationIntent intent)
        {
            /*
            AnimationClip target = null;

            switch (intent.JumpState)
            {
                case JumpState.Start:
                    target = PoseLibrary.Get(PlayerPoses.JumpStart);
                    break;
                case JumpState.Up:
                    target = PoseLibrary.Get(PlayerPoses.JumpUp);
                    break;
                case JumpState.Apex:
                    target = PoseLibrary.Get(PlayerPoses.JumpApex);
                    break;
                case JumpState.Down:
                    target = PoseLibrary.Get(PlayerPoses.JumpLand);
                    break;
                case JumpState.Down:
                    target = PoseLibrary.Get(PlayerPoses.JumpLand);
                    break;
            }

            if (target == null)
            {
                Layers[1].Active = false;
                return;
            }

            SetLayerTarget(
                layer: 1,
                target: target,
                blendSpeed: 8f,
                applyFootIK: false
            );
            */
        }


        private void SolveAttack(IAnimationContext context, AnimationIntent intent)
        {
            /*
            if (intent.AttackPhase == AttackPhase.NoAction)
            {
                Layers[2].Active = false;
                return;
            }

            AnimationClip target = intent.AttackPhase switch
            {
                AttackPhase.Windup => PoseLibrary.Get(PlayerPoses.AttackWindup),
                AttackPhase.Strike => PoseLibrary.Get(PlayerPoses.AttackStrike),
                AttackPhase.Recover => PoseLibrary.Get(PlayerPoses.AttackRecover),
                _ => null
            };

            if (target == null)
                return;

            SetLayerTarget(
                layer: 2,
                target: target,
                blendSpeed: 10f,
                applyFootIK: false
            );
            */
        }

        private void UpdateAttackIK(IAnimationContext context)
        {
            /*
            if (attack == null)
            {
                return;
            }

            // Compute normalized attack progress
            float t = Mathf.Clamp01(context.AttackTimer / attack.Duration);

            // Local offsets from the attack
            Vector3 localPos = attack.GetWeaponLocalOffset(t);
            Quaternion localRot = attack.GetWeaponLocalRotation(t);

            // Convert to world space
            Transform handTransform = Animator.GetBoneTransform(HumanBodyBones.RightHand);
            Transform weaponRoot = Animator.transform; // or weapon parent

            Vector3 targetPosition = weaponRoot.TransformPoint(localPos);
            Quaternion targetRotation = weaponRoot.rotation * localRot;

            // Optional: scale IK weight using MotionCurve
            float ikWeight = attack.MotionCurve.Evaluate(t);

            // Apply IK
            Animator.SetIKPositionWeight(AvatarIKGoal.RightHand, ikWeight);
            Animator.SetIKRotationWeight(AvatarIKGoal.RightHand, ikWeight);
            Animator.SetIKPosition(AvatarIKGoal.RightHand, targetPosition);
            Animator.SetIKRotation(AvatarIKGoal.RightHand, targetRotation);
        }
            */
        }
    }
}