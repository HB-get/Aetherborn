using Aetherborn.Core.Constants;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public class GroundModule : IKinematicsModule
    {
        public ModulePriority Priority { get; } = ModulePriority.Ground;

        public bool ShouldExecute(IKinematicsContext context, MotionIntent motion)
        {
            return !motion.IgnoreGravity && context.LedgeStatus is LedgeStatus.None or LedgeStatus.SteppingUp;
        }

        public void Tick(IKinematicsContext context, MotionIntent motion)
        {
            ProbeGround(context);

            GroundClamp(context);
        }

        /// <summary>
        /// Finds the ground  the entity is currently over
        /// </summary>
        void ProbeGround(IKinematicsContext context)
        {
            // No ground when jumping
            if (context.JumpStage is JumpStatus.Up or JumpStatus.Apex)
            {
                context.Ground.SetGround(context);
                return;
            }

            // No ground detected
            if (!Physics.SphereCast(
                    new Ray(context.NextPosition + context.Up * context.CConfig.Radius, -context.Up),
                    context.CConfig.Radius, out var groundHit, context.KConfig.GroundClampLimit, 
                    GameLayers.EnvironmentMask))
            {
                context.Ground.SetGround(context);
                return;
            }

            float groundAngle = Vector3.Angle(groundHit.normal, context.Up);

            // Check if pressed against a non-vertical wall where spherecast is mistakenly hitting it before ground
            // Perform a raycast to calculate the ground you would have at the wall's base (i.e. if the wall were true vertical)
            // This will also trigger at the very base of a slide which prevents judder trying to walk up one
            if (groundAngle >= context.KConfig.SlideAngle && context.LedgeStatus != LedgeStatus.SteppingUp)
            {
                Vector3 acrossWallVector = Vector3.Cross(groundHit.normal, -context.Up);
                Vector3 downWallVector = Vector3.Cross(acrossWallVector, groundHit.normal);
                if (Physics.Raycast(context.NextPosition - downWallVector * context.KConfig.Tolerance, downWallVector,
                        out RaycastHit slopeBaseHit, Mathf.Infinity, GameLayers.EnvironmentMask) &&
                    (slopeBaseHit.distance - context.KConfig.Tolerance) < context.KConfig.GroundClampLimit)
                {
                    context.Ground.SetGround(context, slopeBaseHit.collider,
                        Mathf.Max(context.KConfig.SkinWidth, slopeBaseHit.distance - context.KConfig.Tolerance),
                        slopeBaseHit.normal, downWallVector);
                    return;
                }
            }

            // None of the other options; standing on some ground
            context.Ground.SetGround(context, groundHit.collider, groundHit.distance - context.KConfig.SkinWidth, 
                groundHit.normal, -context.Up);
        }

        /// <summary>
        /// When grounded, move the entity towards the ground so that distance is 0
        /// </summary>
        void GroundClamp(IKinematicsContext context)
        {
            if (context.IsGrounded && context.WallStatus == WallStatus.None)
            {
                if (Mathf.Abs(context.Ground.Distance) > Vector3.kEpsilon)
                {
                    context.NextPosition += context.Ground.ClampDirection * context.Ground.Distance;
                    context.Ground.SetGround(context, context.Ground.Collider, 0, context.Ground.Normal);
                }
            }
        }
    }
}