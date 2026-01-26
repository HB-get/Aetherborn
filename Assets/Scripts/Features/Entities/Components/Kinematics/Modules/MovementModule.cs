using Aetherborn.Core.Constants;
using System.Linq;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Kinematics module to determine velocity and perform a collide and slide sweep to find the new position
    /// </summary>
    public class MovementModule : IKinematicsModule
    {
        public ModulePriority Priority { get; } = ModulePriority.Movement;

        public bool ShouldExecute(IKinematicsContext context, MotionIntent motion)
        {
            return true;
        }

        public void Tick(IKinematicsContext context, MotionIntent motion)
        {
            SetVelocity(context, motion);
            

            UpdateForwardDirection(context);

            if (motion.IgnoreCollisions)
            {
                context.NextPosition = context.StartPosition + context.FrameVelocity;
                context.MotionPath.Add(new(context.StartPosition, context.NextPosition, default));
                return;
            }
            
            EvaluateMovement(context, context.NextPosition,
                Vector3.ProjectOnPlane(context.FrameVelocity, context.Up), false);
            
            if (context.MotionPath.Count > 0)
            {
                
                context.NextPosition = context.MotionPath.Last().End;
            }

            EvaluateMovement(context, context.NextPosition,
                Vector3.Project(context.FrameVelocity, context.Up), true);

            if (context.MotionPath.Count > 0)
            {
                context.NextPosition = context.MotionPath.Last().End;
            }
        }

        /// <summary>
        /// Update the context with new velocity values
        /// </summary>
        private void SetVelocity(IKinematicsContext context, MotionIntent motion)
        {
            Vector3 velocityDelta = motion.TargetHorizontal - context.HVelocity;
            var maxDelta = motion.TargetHorizontal.sqrMagnitude >= context.HVelocity.sqrMagnitude
                ? motion.MaxAccel : motion.MaxDecel;

            Vector3 acceleration = Vector3.ClampMagnitude(velocityDelta, maxDelta);
            
            context.HVelocity = context.HVelocity + acceleration;

            // Apply vertical impulse
            if (motion.VerticalImpulse != 0)
            {
                context.VVelocity += context.Up * motion.VerticalImpulse;
            }
            else if (!motion.IgnoreGravity)
            {
                context.VVelocity = ApplyGravity(context, motion);
            }
            
            context.FrameVelocity = Vector3.Lerp(context.Velocity, motion.OverrideVelocity, 
                motion.OverrideVelocityLerp) * Time.deltaTime;
        }

        /// <summary>
        /// Updates the context's vertical velocity by applying gravity to it
        /// </summary>
        private Vector3 ApplyGravity(IKinematicsContext context, MotionIntent motion)
        {
            if (context.IsGrounded)
            {
                return Vector3.zero;
            }

            var newVVelocity = context.VVelocity - context.Up * motion.Gravity;
            
            if (newVVelocity.magnitude > context.KConfig.MaxFallSpeed)
            {
                newVVelocity = -context.Up * context.KConfig.MaxFallSpeed;
            }

            return newVVelocity;
        }

        /// <summary>
        /// Updates the config's forward direction to point towards the velocity
        /// </summary>
        private void UpdateForwardDirection(IKinematicsContext context)
        {
            if (context.HVelocity.sqrMagnitude < Vector3.kEpsilonNormalSqrt)
            {
                return;
            }

            context.Forward = context.HVelocity.normalized;
        }

        /// <summary>
        /// Takes a velocity and updates context with a list of points hit through "Collide and Slide" 
        /// </summary>
        Vector3 EvaluateMovement(IKinematicsContext context,
            Vector3 position, Vector3 currentVelocity, bool gravityPass, int depth = 0)
        {
            if (depth == context.KConfig.MaxDepenetrationRecursions)
            {
                return Vector3.zero;
            }

            float dist = currentVelocity.magnitude + context.KConfig.SkinWidth;

            Vector3 point1 = position + context.Up * context.CConfig.Radius;
            Vector3 point2 = position + context.Up * (context.CConfig.Height - context.CConfig.Radius);
            if (Physics.CapsuleCast(point1, point2, context.CConfig.Radius, currentVelocity.normalized,
                    out RaycastHit hit, dist, GameLayers.PenetrationMask))
            {
                Vector3 toSurface = currentVelocity.normalized * (hit.distance - context.KConfig.SkinWidth);

                // If entity is within skinWidth of the surface it's hitting, treat it as touching
                if (toSurface.magnitude <= context.KConfig.SkinWidth)
                {
                    toSurface = Vector3.zero;
                }

                // If the resolution wants the entity to move backwards, ignore this point and finish movement
                if (Vector3.Dot(toSurface, context.FrameVelocity) < 0)
                {
                    return Vector3.zero;
                }

                context.MotionPath.Add(new MotionSegment(position, position + toSurface, hit));
                
                float surfaceAngle = Vector3.Angle(context.Up, hit.normal);
                
                // For the gravity pass; if the surface is shallow enough to stand on, move to its surface and don't slide
                if (gravityPass && context.IsGrounded && surfaceAngle <= context.KConfig.SlideAngle)
                {
                    return toSurface;
                }

                return toSurface + EvaluateMovement(context, position + toSurface,
                    GetRemainingVelocity(context, surfaceAngle, currentVelocity - toSurface, hit.normal, gravityPass),
                        gravityPass, depth + 1);
            }

            // If remaining velocity is not blocked, move the rest of the way
            if (Vector3.Dot(currentVelocity, context.FrameVelocity) > 0)
            {
                context.MotionPath.Add(new MotionSegment(position, position + currentVelocity, default));
                
                return currentVelocity;
            }

            // Not moving
            return Vector3.zero;
        }

        /// <summary>
        /// Returns the remaining movement to use for the next step of the Collide & Slide check
        /// </summary>
        Vector3 GetRemainingVelocity(IKinematicsContext context, float surfaceAngle, 
            Vector3 remainingVelocity, Vector3 hitNormal, bool gravityPass)
        {
            if (surfaceAngle <= context.KConfig.SlideAngle)
            {
                float remainingDistance = remainingVelocity.magnitude;
                return Vector3.ProjectOnPlane(remainingVelocity, hitNormal).normalized * remainingDistance;
            }

            return (context.IsGrounded && !gravityPass)
                ? Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(remainingVelocity, context.Up),
                                         Vector3.ProjectOnPlane(hitNormal, context.Up))
                : Vector3.ProjectOnPlane(remainingVelocity, hitNormal);
        }
    }
}