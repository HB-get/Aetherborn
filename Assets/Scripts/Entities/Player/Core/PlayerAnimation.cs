using System;
using UnityEngine;
using Aetherborn.Entities.Common;
using Aetherborn.Systems.Animation;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Controls animation for the Player
    /// </summary>
    public class PlayerAnimation : CharacterAnimationController<PlayerPoses>
    {
        private LocomotionState _locomotion;

        protected override void SolvePose(CharacterContext ctx)
        {
            SolveLocomotion(ctx);
            //SolveJump(ctx, intent);
            SolveAttack(ctx);
            //Debug.Log($"{Layers[0].Current} -> {Layers[0].Target}");
        }
        
        private void SolveLocomotion(CharacterContext ctx)
        {
            UpdateLocomotionType(ctx);

            switch (_locomotion.LocomotionType)
            {
                case LocomotionType.Idle:
                {
                    UpdateIdlePhase();
                    AnimationClip clip = (int)_locomotion.Phase == 0 ?
                        poseDictionary[PlayerPoses.Idle].Pose :
                        poseDictionary[PlayerPoses.Idle2].Pose;

                    SetLayerTarget(0, clip, curves.Linear);
                    break;
                }
                case LocomotionType.Walk:
                {
                    UpdateStridePhase(ctx.Status.HVelocity.magnitude, ctx.Status.IsGrounded, 
                        ctx.Frame.AnimationIntent.LocomotionSpeed);

                    AnimationClip clip = (int)_locomotion.Phase switch
                    {
                        0 => poseDictionary[PlayerPoses.Walk1].Pose,
                        1 => poseDictionary[PlayerPoses.Walk2].Pose,
                        2 => poseDictionary[PlayerPoses.Walk3].Pose,
                        3 => poseDictionary[PlayerPoses.Walk4].Pose,
                        _ => throw new ArgumentOutOfRangeException(),
                    };

                    SetLayerTarget(0, clip, curves.Linear);
                    break;
                }
                case LocomotionType.Air:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void UpdateLocomotionType(CharacterContext ctx)
        {
            _locomotion.Speed = ctx.Frame.AnimationIntent.LocomotionSpeed;

            LocomotionType newType = _locomotion.Speed == 0 ? LocomotionType.Idle : LocomotionType.Walk;

            if (_locomotion.LocomotionType == newType)
            {
                return;
            }

            _locomotion.LocomotionType = newType;
            _locomotion.Phase = 0;
        }

        private void UpdateIdlePhase()
        {
            const float frequency = 3f;
            
            float increment = Time.fixedDeltaTime * frequency;

            _locomotion.Phase += increment;
            if (_locomotion.Phase > 2)
            {
                _locomotion.Phase -= 2;
            }

            UpdateT(0, increment);
        }

        private void UpdateStridePhase(float speed, bool grounded, float maxRunSpeed)
        {
            float frequency = Mathf.Lerp(2f, 4f, speed / maxRunSpeed);
            float increment = Time.fixedDeltaTime * frequency;

            _locomotion.Phase += increment;
            if (_locomotion.Phase > 4)
            {
                _locomotion.Phase -= 4;
            }

            UpdateT(0, increment);
        }


        private void SolveJump(CharacterContext ctx)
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


        private void SolveAttack(CharacterContext ctx)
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

        private void UpdateAttackIK(CharacterContext ctx)
        {
            /*
            if (attack == null)
            {
                return;
            }

            // Compute normalized attack progress
            float t = Mathf.Clamp01(ctx.AttackTimer / attack.Duration);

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