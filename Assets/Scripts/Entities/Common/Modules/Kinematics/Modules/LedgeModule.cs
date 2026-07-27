using Aetherborn.Core.Constants;
using System;
using System.Linq;
using UnityEngine;

namespace Aetherborn.Entities.Common
{

    /// <summary>
    /// KinematicsController module controlling behaviour around ledges 
    /// Stepping up, stepping down, and virtual ground when walking off
    /// </summary>
    public class LedgeModule : IKinematicsModule
    {
        public ModulePriority Priority => ModulePriority.Ledge;

        public bool ShouldExecute(CharacterContext ctx)
        {
            return ctx.Frame.MotionIntent is { IgnoreCollisions: false, IgnoreGravity: false };
        }

        public void Tick(CharacterContext ctx)
        {
            ctx.Status.LedgeStatus =
                CheckStepUp(ctx) ? LedgeStatus.SteppingUp :
                CheckVirtualLedge(ctx) ? LedgeStatus.VirtualLedge :
                CheckStepDown(ctx) ? LedgeStatus.SteppingDown :
                LedgeStatus.None;
        }

        /// <summary>
        /// Determine if the character is (still) stepping up a ledge
        /// </summary>
        private bool CheckStepUp(CharacterContext ctx)
        {
            if (ctx.Status.JumpState is JumpState.Up || !ctx.Status.IsGrounded)
            {
                return false;
            }

            if (ctx.Status.LedgeStatus == LedgeStatus.SteppingUp)
            {
                return CheckStillSteppingUp(ctx) && ContinueStepUp(ctx);
            }

            return TryStartStepUp(ctx);
        }

        /// <summary>
        /// If the character was stepping up last frame, return true if that hasn't changed
        /// </summary>
        private bool CheckStillSteppingUp(CharacterContext ctx)
        {
            // Character's centre is over the step (reached the top)
            if (!Physics.SphereCast(
                    new Ray(ctx.Frame.NextPosition + Vector3.up * ctx.Config.Radius, -Vector3.up),
                    ctx.Config.Radius, out RaycastHit sphereHit, ctx.Config.Tolerance,
                    GameLayers.EnvironmentMask)
                // The character is supported by a different collider
                || sphereHit.collider != ctx.Status.Ground.Collider
                // If character's centre is over the step (reached the top)
                || ctx.Status.Ground.Collider.Raycast(
                    new Ray(ctx.Frame.NextPosition, -Vector3.up), out _, ctx.Config.Tolerance))
            {
                return false;
            }
            
            // The character has moved away from the step
            Vector3 edgeToEntity = Vector3.ProjectOnPlane(ctx.Frame.StartPosition - sphereHit.point, Vector3.up);
            return Vector3.Dot(ctx.Status.Velocity, edgeToEntity) <= 0;
        }

        /// <summary>
        /// Attempt to step up the ledge for this frame based on velocity
        /// </summary>
        private bool ContinueStepUp(CharacterContext ctx)
        {
            if (ctx.Frame.MotionPath.Count == 0)
            {
                return true;
            }

            MotionSegment segment = ctx.Frame.MotionPath.First();

            if (!segment.Hit.collider)
            {
                return true;
            }

            float forward = ctx.Frame.RealVelocity.magnitude - segment.Length
                + ctx.Config.SkinWidth * 2;

            if (!TryComputeStepUp(ctx, segment, forward, out _, out Vector3 nextPos, out _))
            {
                return false;
            }

            ctx.Frame.NextPosition = nextPos;
            ctx.Frame.MotionPath.Clear();
            ctx.Frame.MotionPath.Add(segment);

            return true;
        }

        /// <summary>
        /// If the character is not currently stepping up, check if they should begin doing so
        /// </summary>
        private bool TryStartStepUp(CharacterContext ctx)
        {
            float remainingVelocity = ctx.Frame.RealVelocity.magnitude;

            for (int i = 0; i < ctx.Frame.MotionPath.Count; i++)
            {
                MotionSegment segment = ctx.Frame.MotionPath[i];
                remainingVelocity -= segment.Length;

                if (!IsValidStepUpSurface(ctx, segment))
                { 
                    continue;
                }

                float forwardDistance = remainingVelocity + ctx.Config.SkinWidth * 2;
                if (!TryComputeStepUp(ctx, segment, forwardDistance, out Vector3 forwardPos,
                        out Vector3 nextPos, out RaycastHit castHit)
                    || !IsValidStepUpLedge(ctx, segment, castHit, forwardPos))
                {
                    continue;
                }

                ctx.Frame.NextPosition = nextPos;
                ctx.Frame.MotionPath.RemoveRange(i + 1, ctx.Frame.MotionPath.Count - (i + 1));
                return true;
            }

            return false;
        }

        /// <summary>
        /// Return true if the checked motion segment has hit an object the character can step up onto
        /// </summary>
        private bool IsValidStepUpSurface(CharacterContext ctx, MotionSegment segment)
        {
            // Does segment have a collider on environment layers
            return segment.Hit.collider
                && ((1 << segment.Hit.collider.gameObject.layer) & GameLayers.EnvironmentMask) != 0;
        }

        /// <summary>
        /// Calculate the new position for the character's step up
        /// </summary>
        private bool TryComputeStepUp(CharacterContext ctx, MotionSegment segment, 
            float forwardDistance, out Vector3 forwardPosition, out Vector3 nextPosition, out RaycastHit castHit)
        {
            forwardPosition = default;
            nextPosition = default;
            castHit = default;

            float maxStepUpHeight = ctx.Config.MaxStepUpHeightRatio * ctx.Config.Height;

            forwardPosition = segment.End
                + forwardDistance * Vector3.ProjectOnPlane(ctx.Status.Velocity, Vector3.up).normalized;
            Vector3 castPoint = forwardPosition
                                + Vector3.up * (maxStepUpHeight + ctx.Config.Radius);

            int originalLayer = segment.Hit.collider.gameObject.layer;
            bool hit;

            try
            {
                segment.Hit.collider.gameObject.layer = GameLayers.TempMaskLayer;

                hit = Physics.SphereCast(new Ray(castPoint, -Vector3.up), ctx.Config.Radius,
                    out castHit, Mathf.Infinity, GameLayers.TempMask);
            }
            finally
            {
                segment.Hit.collider.gameObject.layer = originalLayer;
            }

            if (!hit)
            {
                return false;
            }

            float distance = MathF.Max(0, maxStepUpHeight - castHit.distance + ctx.Config.SkinWidth);

            nextPosition = forwardPosition + Vector3.up * distance;
            return true;
        }

        /// <summary>
        /// Return true if the checked position is a valid position for a step up
        /// </summary>
        private bool IsValidStepUpLedge(CharacterContext ctx, MotionSegment segment,
            RaycastHit castHit, Vector3 newPoint)
        {
            Vector3 entityToEdge = Vector3.ProjectOnPlane(
                    castHit.point - ctx.Frame.StartPosition, Vector3.up).normalized;

            Vector3 frontOrigin = castHit.point - (entityToEdge + Vector3.up) * ctx.Config.Tolerance;
            if (!segment.Hit.collider.Raycast(new Ray(frontOrigin, entityToEdge), 
                    out RaycastHit frontHit, Mathf.Infinity)
                || Vector3.Angle(frontHit.normal, Vector3.up) <= ctx.Config.SlideAngle)
            {
                return false;
            }

            Vector3 topOrigin = castHit.point + (entityToEdge + Vector3.up) * ctx.Config.Tolerance;
            if (!segment.Hit.collider.Raycast(new Ray(topOrigin, -Vector3.up), 
                    out RaycastHit topHit, ctx.Config.Tolerance * 2)
                || Vector3.Angle(topHit.normal, Vector3.up) > ctx.Config.SlideAngle)
            {
                return false;
            }

            float maxStepUpHeight = ctx.Config.MaxStepUpHeightRatio * ctx.Config.Height;

            return Vector3.Dot(topHit.point - newPoint, Vector3.up) <= maxStepUpHeight;
        }

        /// <summary>
        /// Sphere and raycast down to find a potential ledge under the character
        /// </summary>
        private bool TryGetLedgeContacts(CharacterContext ctx, out RaycastHit sphereHit, out RaycastHit rayHit)
        {
            sphereHit = default;
            rayHit = default;

            return Physics.SphereCast(new Ray(ctx.Frame.NextPosition + Vector3.up * ctx.Config.Radius, -Vector3.up),
                    ctx.Config.Radius, out sphereHit,
                    ctx.Config.GroundClampLimit, GameLayers.EnvironmentMask)
                && Physics.Raycast(ctx.Frame.NextPosition, -Vector3.up,
                    out rayHit, Mathf.Infinity, GameLayers.EnvironmentMask)
                && rayHit.collider != sphereHit.collider;
        }

        /// <summary>
        /// Determine if the character should be supported by a virtual ledge
        /// </summary>
        private bool CheckVirtualLedge(CharacterContext ctx)
        {
            // Character is over ledge
            if (!TryGetLedgeContacts(ctx, out RaycastHit sphereHit, out RaycastHit _))
            {
                return false;
            }

            // No ledge/step down if entity's center is on solid ground, or is below or too high above the ledge
            float heightAboveLedge = Vector3.Dot(ctx.Frame.NextPosition - sphereHit.point, Vector3.up);
            if (heightAboveLedge < 0 || heightAboveLedge > ctx.Config.GroundClampLimit)
            {
                return false;
            }

            // No ledge if the entity is too far away from the ledge horizontally
            float virtualLedgeWidth = ctx.Config.VirtualLedgeWidthRatio * ctx.Config.Radius;
            Vector3 edgeToEntity = Vector3.ProjectOnPlane(ctx.Frame.NextPosition - sphereHit.point, Vector3.up);
            if (edgeToEntity.magnitude > virtualLedgeWidth)
            {
                return false;
            }

            // Get normal on top of ledge
            Vector3 topCheckOrigin = sphereHit.point 
                - edgeToEntity.normalized * ctx.Config.Tolerance
                + Vector3.up * ctx.Config.SkinWidth;
            if (!sphereHit.collider.Raycast(
                    new Ray(topCheckOrigin, -Vector3.up), out RaycastHit ledgeTopHit, Mathf.Infinity))
            {
                return false;
            }

            float currentHeight = Vector3.Dot(ctx.Frame.NextPosition - ledgeTopHit.point, Vector3.up);
            float targetHeight = KinematicsHelpers.GetSphereBaseHeightOnSlope(
                ctx.Config.Radius, ledgeTopHit.normal) + ctx.Config.SkinWidth;

            ctx.Frame.NextPosition += Vector3.up * (targetHeight - currentHeight);
            ctx.Status.Ground.SetGround(ctx, sphereHit.collider, 0, ledgeTopHit.normal, -Vector3.up);
            
            return true;
        }

        /// <summary>
        /// Determine if the character should step down
        /// </summary>
        private bool CheckStepDown(CharacterContext ctx)
        {
            // Character is over ledge
            if (!TryGetLedgeContacts(ctx, out RaycastHit sphereHit, out RaycastHit rayHit)
            // When close enough to floor, leave to ground clamping
                || rayHit.distance < ctx.Config.Tolerance)
            {
                return false;
            }

            // No step down if the side of the ledge is less steep than slide angle (or you're just at the bottom of a slope)
            Vector3 edgeToEntity = Vector3.ProjectOnPlane(ctx.Frame.NextPosition - sphereHit.point, Vector3.up).normalized;
            
            if (!sphereHit.collider.Raycast(
                    new Ray(sphereHit.point - (Vector3.up - edgeToEntity) * ctx.Config.Tolerance, -edgeToEntity),
                    out RaycastHit ledgeSideHit, Mathf.Infinity)
                || Vector3.Angle(ledgeSideHit.normal, Vector3.up) < ctx.Config.SlideAngle)
            {
                return false;
            }

            ctx.Status.Ground.SetGround(ctx);
            return true;
        }
    }
}