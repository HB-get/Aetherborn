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

        public bool ShouldExecute(IKinematicsContext context, MotionIntent motion)
        {
            return motion is { ignoreCollisions: false, ignoreGravity: false };
        }

        public void Tick(IKinematicsContext context, MotionIntent motion)
        {
            context.LedgeStatus =
                CheckStepUp(context) ? LedgeStatus.SteppingUp :
                CheckVirtualLedge(context) ? LedgeStatus.VirtualLedge :
                CheckStepDown(context) ? LedgeStatus.SteppingDown :
                LedgeStatus.None;
        }

        /// <summary>
        /// Determine if the character is (still) stepping up a ledge
        /// </summary>
        private bool CheckStepUp(IKinematicsContext context)
        {
            if (context.JumpState is JumpState.Up || !context.IsGrounded)
            {
                return false;
            }

            if (context.LedgeStatus == LedgeStatus.SteppingUp)
            {
                return CheckStillSteppingUp(context) && ContinueStepUp(context);
            }

            return TryStartStepUp(context);
        }

        /// <summary>
        /// If the character was stepping up last frame, return true if that hasn't changed
        /// </summary>
        private bool CheckStillSteppingUp(IKinematicsContext context)
        {
            // Character's centre is over the step (reached the top)
            if (!Physics.SphereCast(
                    new Ray(context.NextPosition + context.Up * context.CConfig.radius, -context.Up),
                    context.CConfig.radius, out RaycastHit sphereHit, context.KConfig.tolerance,
                    GameLayers.EnvironmentMask)
                // The character is supported by a different collider
                || sphereHit.collider != context.Ground.Collider
                // If character's centre is over the step (reached the top)
                || context.Ground.Collider.Raycast(
                    new Ray(context.NextPosition, -context.Up), out _, context.KConfig.tolerance))
            {
                return false;
            }
            
            // The character has moved away from the step
            Vector3 edgeToEntity = Vector3.ProjectOnPlane(context.StartPosition - sphereHit.point, context.Up);
            return Vector3.Dot(context.Velocity, edgeToEntity) <= 0;
        }

        /// <summary>
        /// Attempt to step up the ledge for this frame based on velocity
        /// </summary>
        private bool ContinueStepUp(IKinematicsContext context)
        {
            if (context.MotionPath.Count == 0)
            {
                return true;
            }

            MotionSegment segment = context.MotionPath.First();

            if (!segment.Hit.collider)
            {
                return true;
            }

            float forward = context.FrameVelocity.magnitude - segment.Length
                + context.KConfig.skinWidth * 2;

            if (!TryComputeStepUp(context, segment, forward, out _, out Vector3 nextPos, out _))
            {
                return false;
            }

            context.NextPosition = nextPos;
            context.MotionPath.Clear();
            context.MotionPath.Add(segment);

            return true;
        }

        /// <summary>
        /// If the character is not currently stepping up, check if they should begin doing so
        /// </summary>
        private bool TryStartStepUp(IKinematicsContext context)
        {
            float remainingVelocity = context.FrameVelocity.magnitude;

            for (int i = 0; i < context.MotionPath.Count; i++)
            {
                MotionSegment segment = context.MotionPath[i];
                remainingVelocity -= segment.Length;

                if (!IsValidStepUpSurface(context, segment))
                { 
                    continue;
                }

                float forwardDistance = remainingVelocity + context.KConfig.skinWidth * 2;
                if (!TryComputeStepUp(context, segment, forwardDistance, out Vector3 forwardPos,
                        out Vector3 nextPos, out RaycastHit castHit)
                    || !IsValidStepUpLedge(context, segment, castHit, forwardPos))
                {
                    continue;
                }

                context.NextPosition = nextPos;
                context.MotionPath.RemoveRange(i + 1, context.MotionPath.Count - (i + 1));
                return true;
            }

            return false;
        }

        /// <summary>
        /// Return true if the checked motion segment has hit an object the character can step up onto
        /// </summary>
        private bool IsValidStepUpSurface(IKinematicsContext context, MotionSegment segment)
        {
            // Does segment have a collider on environment layers
            return segment.Hit.collider
                && ((1 << segment.Hit.collider.gameObject.layer) & GameLayers.EnvironmentMask) != 0;
        }

        /// <summary>
        /// Calculate the new position for the character's step up
        /// </summary>
        private bool TryComputeStepUp(IKinematicsContext context, MotionSegment segment, 
            float forwardDistance, out Vector3 forwardPosition, out Vector3 nextPosition, out RaycastHit castHit)
        {
            forwardPosition = default;
            nextPosition = default;
            castHit = default;

            float maxStepUpHeight = context.KConfig.maxStepUpHeightRatio * context.CConfig.height;

            forwardPosition = segment.End
                + forwardDistance * Vector3.ProjectOnPlane(context.Velocity, context.Up).normalized;
            Vector3 castPoint = forwardPosition
                                + context.Up * (maxStepUpHeight + context.CConfig.radius);

            int originalLayer = segment.Hit.collider.gameObject.layer;
            bool hit;

            try
            {
                segment.Hit.collider.gameObject.layer = GameLayers.TempMaskLayer;

                hit = Physics.SphereCast(new Ray(castPoint, -context.Up), context.CConfig.radius,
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

            float distance = MathF.Max(0, maxStepUpHeight - castHit.distance + context.KConfig.skinWidth);

            nextPosition = forwardPosition + context.Up * distance;
            return true;
        }

        /// <summary>
        /// Return true if the checked position is a valid position for a step up
        /// </summary>
        private bool IsValidStepUpLedge(IKinematicsContext context, MotionSegment segment,
            RaycastHit castHit, Vector3 newPoint)
        {
            Vector3 entityToEdge = Vector3.ProjectOnPlane(
                    castHit.point - context.StartPosition, context.Up).normalized;

            Vector3 frontOrigin = castHit.point - (entityToEdge + context.Up) * context.KConfig.tolerance;
            if (!segment.Hit.collider.Raycast(new Ray(frontOrigin, entityToEdge), 
                    out RaycastHit frontHit, Mathf.Infinity)
                || Vector3.Angle(frontHit.normal, context.Up) <= context.KConfig.slideAngle)
            {
                return false;
            }

            Vector3 topOrigin = castHit.point + (entityToEdge + context.Up) * context.KConfig.tolerance;
            if (!segment.Hit.collider.Raycast(new Ray(topOrigin, -context.Up), 
                    out RaycastHit topHit, context.KConfig.tolerance * 2)
                || Vector3.Angle(topHit.normal, context.Up) > context.KConfig.slideAngle)
            {
                return false;
            }

            float maxStepUpHeight = context.KConfig.maxStepUpHeightRatio * context.CConfig.height;

            return Vector3.Dot(topHit.point - newPoint, context.Up) <= maxStepUpHeight;
        }

        /// <summary>
        /// Sphere and raycast down to find a potential ledge under the character
        /// </summary>
        private bool TryGetLedgeContacts(IKinematicsContext context, out RaycastHit sphereHit, out RaycastHit rayHit)
        {
            sphereHit = default;
            rayHit = default;

            return Physics.SphereCast(new Ray(context.NextPosition + context.Up * context.CConfig.radius, -context.Up),
                    context.CConfig.radius, out sphereHit,
                    context.KConfig.groundClampLimit, GameLayers.EnvironmentMask)
                && Physics.Raycast(context.NextPosition, -context.Up,
                    out rayHit, Mathf.Infinity, GameLayers.EnvironmentMask)
                && rayHit.collider != sphereHit.collider;
        }

        /// <summary>
        /// Determine if the character should be supported by a virtual ledge
        /// </summary>
        private bool CheckVirtualLedge(IKinematicsContext context)
        {
            // Character is over ledge
            if (!TryGetLedgeContacts(context, out RaycastHit sphereHit, out RaycastHit _))
            {
                return false;
            }

            // No ledge/step down if entity's center is on solid ground, or is below or too high above the ledge
            float heightAboveLedge = Vector3.Dot(context.NextPosition - sphereHit.point, context.Up);
            if (heightAboveLedge < 0 || heightAboveLedge > context.KConfig.groundClampLimit)
            {
                return false;
            }

            // No ledge if the entity is too far away from the ledge horizontally
            float virtualLedgeWidth = context.KConfig.virtualLedgeWidthRatio * context.CConfig.radius;
            Vector3 edgeToEntity = Vector3.ProjectOnPlane(context.NextPosition - sphereHit.point, context.Up);
            if (edgeToEntity.magnitude > virtualLedgeWidth)
            {
                return false;
            }

            // Get normal on top of ledge
            Vector3 topCheckOrigin = sphereHit.point 
                - edgeToEntity.normalized * context.KConfig.tolerance
                + context.Up * context.KConfig.skinWidth;
            if (!sphereHit.collider.Raycast(new Ray(topCheckOrigin, -context.Up), out RaycastHit ledgeTopHit, Mathf.Infinity))
            {
                return false;
            }

            float currentHeight = Vector3.Dot(context.NextPosition - ledgeTopHit.point, context.Up);
            float targetHeight = KinematicsHelpers.GetSphereBaseHeightOnSlope(
                context, ledgeTopHit.normal) + context.KConfig.skinWidth;

            context.NextPosition += context.Up * (targetHeight - currentHeight);
            context.Ground.SetGround(context, sphereHit.collider, 0, ledgeTopHit.normal, -context.Up);
            
            return true;
        }

        /// <summary>
        /// Determine if the character should step down
        /// </summary>
        private bool CheckStepDown(IKinematicsContext context)
        {
            // Character is over ledge
            if (!TryGetLedgeContacts(context, out RaycastHit sphereHit, out RaycastHit rayHit)
            // When close enough to floor, leave to ground clamping
                || rayHit.distance < context.KConfig.tolerance)
            {
                return false;
            }

            // No step down if the side of the ledge is less steep than slide angle (or you're just at the bottom of a slope)
            Vector3 edgeToEntity = Vector3.ProjectOnPlane(context.NextPosition - sphereHit.point, context.Up).normalized;
            
            if (!sphereHit.collider.Raycast(
                    new Ray(sphereHit.point - (context.Up - edgeToEntity) * context.KConfig.tolerance, -edgeToEntity),
                    out RaycastHit ledgeSideHit, Mathf.Infinity)
                || Vector3.Angle(ledgeSideHit.normal, context.Up) < context.KConfig.slideAngle)
            {
                return false;
            }

            context.Ground.SetGround(context);
            return true;
        }
    }
}