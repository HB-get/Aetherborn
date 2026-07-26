using Aetherborn.Core.Constants;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public class GroundModule : IKinematicsModule
    {
        public ModulePriority Priority => ModulePriority.Ground;

        public bool ShouldExecute(CharacterContext ctx)
        {
            return !ctx.Frame.MotionIntent.IgnoreGravity && ctx.Status.LedgeStatus is LedgeStatus.None or LedgeStatus.SteppingUp;
        }

        public void Tick(CharacterContext ctx)
        {
            ProbeGround(ctx);

            GroundClamp(ctx);
        }

        /// <summary>
        /// Finds the ground  the entity is currently over
        /// </summary>
        private void ProbeGround(CharacterContext ctx)
        {
            // No ground when jumping
            if (ctx.Status.JumpState is JumpState.Up or JumpState.Apex)
            {
                ctx.Status.Ground.SetGround(ctx);
                return;
            }

            // No ground detected
            if (!Physics.SphereCast(
                    new Ray(ctx.Frame.NextPosition + Vector3.up * ctx.Config.radius, -Vector3.up),
                    ctx.Config.radius, out RaycastHit groundHit, ctx.Config.groundClampLimit, 
                    GameLayers.EnvironmentMask))
            {
                ctx.Status.Ground.SetGround(ctx);
                return;
            }

            float groundAngle = Vector3.Angle(groundHit.normal, Vector3.up);

            // Check if pressed against a non-vertical wall where spherecast is mistakenly hitting it before ground
            // Perform a raycast to calculate the ground you would have at the wall's base (i.e. if the wall were true vertical)
            // This will also trigger at the very base of a slide which prevents judder trying to walk up one
            if (groundAngle >= ctx.Config.slideAngle && ctx.Status.LedgeStatus != LedgeStatus.SteppingUp)
            {
                Vector3 acrossWallVector = Vector3.Cross(groundHit.normal, -Vector3.up);
                Vector3 downWallVector = Vector3.Cross(acrossWallVector, groundHit.normal);
                if (Physics.Raycast(ctx.Frame.NextPosition - downWallVector * ctx.Config.tolerance, downWallVector,
                        out RaycastHit slopeBaseHit, Mathf.Infinity, GameLayers.EnvironmentMask) &&
                    slopeBaseHit.distance - ctx.Config.tolerance < ctx.Config.groundClampLimit)
                {
                    ctx.Status.Ground.SetGround(ctx, slopeBaseHit.collider,
                        Mathf.Max(ctx.Config.skinWidth, slopeBaseHit.distance - ctx.Config.tolerance),
                        slopeBaseHit.normal, downWallVector);
                    return;
                }
            }

            // NoAction of the other options; standing on some ground
            ctx.Status.Ground.SetGround(ctx, groundHit.collider, groundHit.distance - ctx.Config.skinWidth, 
                groundHit.normal, -Vector3.up);
        }

        /// <summary>
        /// When grounded, move the entity towards the ground so that distance is 0
        /// </summary>
        private void GroundClamp(CharacterContext ctx)
        {
            if (!ctx.Status.IsGrounded || ctx.Status.WallStatus != WallStatus.None)
            {
                return;
            }

            if (!(Mathf.Abs(ctx.Status.Ground.Distance) > Vector3.kEpsilon))
            {
                return;
            }

            ctx.Frame.NextPosition += ctx.Status.Ground.ClampDirection * ctx.Status.Ground.Distance;
            ctx.Status.Ground.SetGround(ctx, ctx.Status.Ground.Collider, 0, ctx.Status.Ground.Normal);
        }
    }
}