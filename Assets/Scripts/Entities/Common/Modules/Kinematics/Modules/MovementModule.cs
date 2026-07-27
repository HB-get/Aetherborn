using Aetherborn.Core.Constants;
using System.Linq;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// KinematicsController module to determine velocity and perform a collide and slide sweep to find the new position
    /// </summary>
    public class MovementModule : IKinematicsModule
    {
        public ModulePriority Priority => ModulePriority.Movement;

        public bool ShouldExecute(CharacterContext ctx)
        {
            return true;
        }

        public void Tick(CharacterContext ctx)
        {
            SetVelocity(ctx);

            UpdateForwardDirection(ctx);

            if (ctx.Frame.MotionIntent.IgnoreCollisions)
            {
                ctx.Frame.NextPosition = ctx.Frame.StartPosition + ctx.Frame.RealVelocity;
                ctx.Frame.MotionPath.Add(
                    new MotionSegment(ctx.Frame.StartPosition, ctx.Frame.NextPosition, default));
                return;
            }
            
            EvaluateMovement(ctx, ctx.Frame.NextPosition,
                Vector3.ProjectOnPlane(ctx.Frame.RealVelocity, Vector3.up), false);
            
            if (ctx.Frame.MotionPath.Count > 0)
            {
                
                ctx.Frame.NextPosition = ctx.Frame.MotionPath.Last().End;
            }

            EvaluateMovement(ctx, ctx.Frame.NextPosition,
                Vector3.Project(ctx.Frame.RealVelocity, Vector3.up), true);

            if (ctx.Frame.MotionPath.Count > 0)
            {
                ctx.Frame.NextPosition = ctx.Frame.MotionPath.Last().End;
            }
        }

        /// <summary>
        /// Update the ctx with new velocity values
        /// </summary>
        private void SetVelocity(CharacterContext ctx)
        {
            Vector3 velocityDelta = ctx.Frame.MotionIntent.TargetHorizontal - ctx.Status.HVelocity;
            float maxDelta = ctx.Frame.MotionIntent.TargetHorizontal.sqrMagnitude >= ctx.Status.HVelocity.sqrMagnitude
                ? ctx.Frame.MotionIntent.MaxAccel : ctx.Frame.MotionIntent.MaxDecel;

            Vector3 acceleration = Vector3.ClampMagnitude(velocityDelta, maxDelta);
            
            ctx.Status.HVelocity += acceleration;

            // Apply vertical impulse
            if (ctx.Frame.MotionIntent.VerticalImpulse != 0)
            {
                ctx.Status.VVelocity += Vector3.up * ctx.Frame.MotionIntent.VerticalImpulse;
            }
            else if (!ctx.Frame.MotionIntent.IgnoreGravity)
            {
                ctx.Status.VVelocity = ApplyGravity(ctx);
            }
            
            ctx.Frame.RealVelocity = Vector3.Lerp(ctx.Status.Velocity, ctx.Frame.MotionIntent.OverrideVelocity, 
                ctx.Frame.MotionIntent.OverrideVelocityLerp) * Time.fixedDeltaTime;

        }

        /// <summary>
        /// Updates the ctx's vertical velocity by applying gravity to it
        /// </summary>
        private Vector3 ApplyGravity(CharacterContext ctx)
        {
            if (ctx.Status.IsGrounded)
            {
                return Vector3.zero;
            }

            Vector3 newVVelocity = ctx.Status.VVelocity - Vector3.up * ctx.Frame.MotionIntent.Gravity;
            
            if (newVVelocity.magnitude > ctx.Config.MaxFallSpeed)
            {
                newVVelocity = -Vector3.up * ctx.Config.MaxFallSpeed;
            }

            return newVVelocity;
        }

        /// <summary>
        /// Updates the config's forward direction to point towards the velocity
        /// </summary>
        private void UpdateForwardDirection(CharacterContext ctx)
        {
            if (ctx.Status.HVelocity.sqrMagnitude < Vector3.kEpsilonNormalSqrt)
            {
                return;
            }

            ctx.Status.Forward = ctx.Status.HVelocity.normalized;
        }

        /// <summary>
        /// Takes a velocity and updates ctx with a list of points hit through "Collide and Slide" 
        /// </summary>
        private Vector3 EvaluateMovement(CharacterContext ctx,
            Vector3 position, Vector3 currentVelocity, bool gravityPass, int depth = 0)
        {
            if (depth == ctx.Config.MaxDepenetrationRecursions)
            {
                return Vector3.zero;
            }

            float dist = currentVelocity.magnitude + ctx.Config.SkinWidth;

            Vector3 point1 = position + Vector3.up * ctx.Config.Radius;
            Vector3 point2 = position + Vector3.up * (ctx.Config.Height - ctx.Config.Radius);
            if (Physics.CapsuleCast(point1, point2, ctx.Config.Radius, currentVelocity.normalized,
                    out RaycastHit hit, dist, GameLayers.PenetrationMask))
            {
                Vector3 toSurface = currentVelocity.normalized * (hit.distance - ctx.Config.SkinWidth);

                // If entity is within skinWidth of the surface it's hitting, treat it as touching
                if (toSurface.magnitude <= ctx.Config.SkinWidth)
                {
                    toSurface = Vector3.zero;
                }

                // If the resolution wants the entity to move backwards, ignore this point and finish movement
                if (Vector3.Dot(toSurface, ctx.Frame.RealVelocity) < 0)
                {
                    return Vector3.zero;
                }

                ctx.Frame.MotionPath.Add(new MotionSegment(position, position + toSurface, hit));
                
                float surfaceAngle = Vector3.Angle(Vector3.up, hit.normal);
                
                // For the gravity pass; if the surface is shallow enough to stand on, move to its surface and don't slide
                if (gravityPass && ctx.Status.IsGrounded && surfaceAngle <= ctx.Config.SlideAngle)
                {
                    return toSurface;
                }

                return toSurface + EvaluateMovement(ctx, position + toSurface,
                    GetRemainingVelocity(ctx, surfaceAngle, currentVelocity - toSurface, hit.normal, gravityPass),
                        gravityPass, depth + 1);
            }

            // If remaining velocity is not blocked, move the rest of the way
            if (Vector3.Dot(currentVelocity, ctx.Frame.RealVelocity) <= 0)
            {
                return Vector3.zero;
            }

            ctx.Frame.MotionPath.Add(new MotionSegment(position, position + currentVelocity, default));
                
            return currentVelocity;

            // Not moving
        }

        /// <summary>
        /// Returns the remaining movement to use for the next step of the Collide & Slide check
        /// </summary>
        private Vector3 GetRemainingVelocity(CharacterContext ctx, float surfaceAngle, 
            Vector3 remainingVelocity, Vector3 hitNormal, bool gravityPass)
        {
            if (surfaceAngle > ctx.Config.SlideAngle)
            {
                return ctx.Status.IsGrounded && !gravityPass
                    ? Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(remainingVelocity, Vector3.up),
                        Vector3.ProjectOnPlane(hitNormal, Vector3.up))
                    : Vector3.ProjectOnPlane(remainingVelocity, hitNormal);
            }

            float remainingDistance = remainingVelocity.magnitude;
            return Vector3.ProjectOnPlane(remainingVelocity, hitNormal).normalized * remainingDistance;

        }
    }
}