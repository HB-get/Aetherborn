using Aetherborn.Core.Constants;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public class CollisionModule : IKinematicsModule
    {
        public ModulePriority Priority => ModulePriority.Collision;

        public bool ShouldExecute(CharacterContext ctx)
        {
            return !ctx.Frame.MotionIntent.IgnoreCollisions;
        }

        public void Tick(CharacterContext ctx)
        {
            if (ctx.Status.LedgeStatus == LedgeStatus.None)
            {
                HandleRoofHit(ctx);
            }
            
            Depenetrate(ctx, ctx.Frame.NextPosition);

            CollectContacts(ctx);
        }

        /// <summary>
        /// Zeros vertical velocity when colliding with a roof
        /// </summary>
        private void HandleRoofHit(CharacterContext ctx)
        {
            foreach (MotionSegment segment in ctx.Frame.MotionPath)
            {
                if (!segment.Hit.collider)
                {
                    continue;
                }

                // Ignore if the slope is steep enough - entity should just skate up it
                if (Vector3.Angle(segment.Hit.normal, -Vector3.up) > ctx.Config.RoofAngle)
                {
                    continue;
                }

                // Ignore if the point where the entity hit is below their center
                Vector3 center = ctx.Frame.StartPosition + Vector3.up * (ctx.Config.Height / 2);
                if (Vector3.Dot(segment.Hit.point - center, Vector3.up) < 0)
                {
                    continue;
                }

                // Get collision surface normal and its horizontal component
                Vector3 roofNormal = segment.Hit.normal;
                Vector3 horizontalNormal = Vector3.ProjectOnPlane(roofNormal, Vector3.up);

                // Stop velocity into the roof
                ctx.Status.VVelocity = Vector3.zero;
                ctx.Status.HVelocity = Vector3.ProjectOnPlane(ctx.Status.HVelocity, horizontalNormal);

                return;
            }
        }

        /// <summary>
        /// Find all colliders overlapping entity and move the entity out of them
        /// Repeat if the object moves in case the depenetration causes a new penetration.
        /// Return the final position
        /// </summary>
        private void Depenetrate(CharacterContext ctx, Vector3 finalPosition)
        {
            for (int depth = 0; depth < ctx.Config.MaxDepenetrationRecursions; depth++)
            {
                bool hasMoved = false;

                Collider[] overlappedCols = KinematicsHelpers.OverlapCharacter(
                    ctx.Config.Radius, ctx.Config.Height, finalPosition, GameLayers.PenetrationMask);

                // Negate penetration for any overlapped colliders
                foreach (Collider col in overlappedCols)
                {
                    if (!col)
                    {
                        // It's a Collider[10], any active colliders will be at the start
                        // When it hits a null there's no more after that
                        return;
                    }
                    
                    if (col == ctx.Collider)
                    {
                        continue;
                    }

                    if (!Physics.ComputePenetration(ctx.Collider, finalPosition, ctx.Frame.NextRotation, col,
                            col.gameObject.transform.position, col.gameObject.transform.rotation,
                            out Vector3 direction, out float distance))
                    {
                        continue;
                    }

                    finalPosition += direction * (distance + ctx.Config.SkinWidth);
                    hasMoved = true;
                }

                // Exit checks if the last overlap check has resulted in no movement
                if (hasMoved)
                {
                    continue;
                }

                ctx.Frame.NextPosition = finalPosition;
                return;
            }
        }

        /// <summary>
        /// Creates a list of all contacts detected by collisions this frame
        /// </summary>
        private void CollectContacts(CharacterContext ctx)
        {
            Collider[] volumeEvents = KinematicsHelpers.OverlapCharacter(
                ctx.Config.Radius, ctx.Config.Height, ctx.Frame.NextPosition, GameLayers.VirtualMask);
            foreach (Collider collider in volumeEvents)
            {
                ctx.Frame.ContactHits.Add(new ContactHit
                {
                    Col = collider,
                    Type = ContactType.VolumeEvent,
                });
            }
            
            foreach (MotionSegment segment in ctx.Frame.MotionPath)
            {
                if (segment.Hit.collider)
                {
                    ctx.Frame.ContactHits.Add(new ContactHit
                    {
                        Col = segment.Hit.collider,
                        Point = segment.Hit.point,
                        Velocity = ctx.Frame.RealVelocity,
                        Normal = segment.Hit.normal,
                        Type = ContactType.SweepContact,
                    });
                }
            }
        }
    }
}