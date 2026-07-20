using Aetherborn.Core.Constants;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public class GroundModule : IKinematicsModule
    {
        public ModulePriority Priority => ModulePriority.Ground;

        public bool ShouldExecute(IKinematicsContext context, MotionIntent motion)
        {
            return !motion.ignoreGravity && context.LedgeStatus is LedgeStatus.None or LedgeStatus.SteppingUp;
        }

        public void Tick(IKinematicsContext context, MotionIntent motion)
        {
            ProbeGround(context);

            GroundClamp(context);
        }

        /// <summary>
        /// Finds the ground  the entity is currently over
        /// </summary>
        private void ProbeGround(IKinematicsContext context)
        {
            // No ground when jumping
            if (context.JumpState is JumpState.Up or JumpState.Apex)
            {
                context.Ground.SetGround(context);
                return;
            }

            // No ground detected
            if (!Physics.SphereCast(
                    new Ray(context.NextPosition + context.Up * context.CConfig.radius, -context.Up),
                    context.CConfig.radius, out RaycastHit groundHit, context.KConfig.groundClampLimit, 
                    GameLayers.EnvironmentMask))
            {
                context.Ground.SetGround(context);
                return;
            }

            float groundAngle = Vector3.Angle(groundHit.normal, context.Up);

            // Check if pressed against a non-vertical wall where spherecast is mistakenly hitting it before ground
            // Perform a raycast to calculate the ground you would have at the wall's base (i.e. if the wall were true vertical)
            // This will also trigger at the very base of a slide which prevents judder trying to walk up one
            if (groundAngle >= context.KConfig.slideAngle && context.LedgeStatus != LedgeStatus.SteppingUp)
            {
                Vector3 acrossWallVector = Vector3.Cross(groundHit.normal, -context.Up);
                Vector3 downWallVector = Vector3.Cross(acrossWallVector, groundHit.normal);
                if (Physics.Raycast(context.NextPosition - downWallVector * context.KConfig.tolerance, downWallVector,
                        out RaycastHit slopeBaseHit, Mathf.Infinity, GameLayers.EnvironmentMask) &&
                    slopeBaseHit.distance - context.KConfig.tolerance < context.KConfig.groundClampLimit)
                {
                    context.Ground.SetGround(context, slopeBaseHit.collider,
                        Mathf.Max(context.KConfig.skinWidth, slopeBaseHit.distance - context.KConfig.tolerance),
                        slopeBaseHit.normal, downWallVector);
                    return;
                }
            }

            // NoAction of the other options; standing on some ground
            context.Ground.SetGround(context, groundHit.collider, groundHit.distance - context.KConfig.skinWidth, 
                groundHit.normal, -context.Up);
        }

        /// <summary>
        /// When grounded, move the entity towards the ground so that distance is 0
        /// </summary>
        private void GroundClamp(IKinematicsContext context)
        {
            if (!context.IsGrounded || context.WallStatus != WallStatus.None)
            {
                return;
            }

            if (!(Mathf.Abs(context.Ground.Distance) > Vector3.kEpsilon))
            {
                return;
            }

            context.NextPosition += context.Ground.ClampDirection * context.Ground.Distance;
            context.Ground.SetGround(context, context.Ground.Collider, 0, context.Ground.Normal);
        }
    }
}