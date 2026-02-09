using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Controls animation for the Player
    /// </summary>
    public class PlayerAnimation : CharacterAnimationController<PlayerPoses>, ICharacterAnimationController
    {
        protected LocomotionState Locomotion;

        public PlayerAnimation(Animator animator, PoseLibrary<PlayerPoses> poseLibrary) 
            : base(animator, poseLibrary) { }

        protected override void SolvePose(IAnimationContext context, AnimationIntent intent)
        {
            SolveLocomotion(context, intent);
            //SolveJump(context, intent);
            //SolveAttack(context, intent);
            Debug.Log($"{Layers[0].Current} -> {Layers[0].Target}");
        }

        /*public void OnAnimatorIK(int layerIndex)
        {
            UpdateAttackIK(currentContext, currentAttack);
        }*/

        void SolveLocomotion(IAnimationContext context, AnimationIntent intent)
        {
            UpdateLocomotionType(intent);
            
            if (Locomotion.LocomotionType == LocomotionType.Idle)
            {
                Locomotion.Phase = 0;

                if (Layers[0].T == 0)
                {
                    Locomotion.Phase = 1;
                }

                var clip = Locomotion.Phase == 0 ?
                    PoseLibrary.Get(PlayerPoses.Idle).Pose :
                    PoseLibrary.Get(PlayerPoses.Idle2).Pose;
                
                SetLayerTarget(0, clip, CurveLibrary.Instance.linear);
                return;
            }
            else if (Locomotion.LocomotionType == LocomotionType.Walk)
            {
                UpdateStridePhase(context.HVelocity.magnitude, context.IsGrounded, intent.LocomotionSpeed);

                var clip1 = Locomotion.Phase switch
                {
                    0 => PoseLibrary.Get(PlayerPoses.Walk1).Pose,
                    1 => PoseLibrary.Get(PlayerPoses.Walk2).Pose,
                    2 => PoseLibrary.Get(PlayerPoses.Walk3).Pose,
                    3 => PoseLibrary.Get(PlayerPoses.Walk4).Pose,
                };

                var clip2 = Locomotion.Phase switch
                {
                    0 => PoseLibrary.Get(PlayerPoses.Walk2).Pose,
                    1 => PoseLibrary.Get(PlayerPoses.Walk3).Pose,
                    2 => PoseLibrary.Get(PlayerPoses.Walk4).Pose,
                    3 => PoseLibrary.Get(PlayerPoses.Walk1).Pose,
                };
                SetLayerTarget(0, clip2, CurveLibrary.Instance.linear, clip1);
            }

            void UpdateLocomotionType(AnimationIntent intent)
            {
                Locomotion.Speed = intent.LocomotionSpeed;

                if (Locomotion.Speed == 0)
                {
                    Locomotion.LocomotionType = LocomotionType.Idle;
                }
                else
                {
                    Locomotion.LocomotionType = LocomotionType.Walk;
                }
            }

            void UpdateStridePhase(float speed, bool grounded, float maxRunSpeed)
            {
                float frequency = 0;
                if (speed < 0.1f)
                {
                    frequency = 1f;
                }
                else
                {
                    frequency = Mathf.Lerp(2f, 4f, speed / maxRunSpeed);
                }

                var t = (Layers[0].T + Time.deltaTime * frequency);
                if (t > 1)
                {
                    t %= 1f;
                    Locomotion.Phase = (Locomotion.Phase + 1) % 4;
                }

                Layers[0].T = t;
            }


            void SolveJump(IAnimationContext context, AnimationIntent intent)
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


            void SolveAttack(IAnimationContext context, AnimationIntent intent)
            {
                /*
                if (intent.AttackPhase == AttackPhase.None)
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

            void UpdateAttackIK(IAnimationContext context)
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
}