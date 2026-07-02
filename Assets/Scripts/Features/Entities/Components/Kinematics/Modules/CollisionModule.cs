using Aetherborn.Core.Constants;
using Unity.VisualScripting;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public class CollisionModule : IKinematicsModule
    {
        public ModulePriority Priority { get; } = ModulePriority.Collision;

        public bool ShouldExecute(IKinematicsContext context, MotionIntent motion)
        {
            return !motion.IgnoreCollisions;
        }

        public void Tick(IKinematicsContext context, MotionIntent motion)
        {
            if (context.LedgeStatus == LedgeStatus.None)
            {
                HandleRoofHit(context);
            }

            Depenetrate(context, context.NextPosition);

            CollectContacts(context);
        }

        /// <summary>
        /// Zeros vertical velocity when colliding with a roof
        /// </summary>
        private void HandleRoofHit(IKinematicsContext context)
        {
            foreach (var segment in context.MotionPath)
            {
                if (segment.Hit.collider == null)
                {
                    continue;
                }

                // Ignore if the slope is steep enough - entity should just skate up it
                if (Vector3.Angle(segment.Hit.normal, -context.Up) > context.KConfig.RoofAngle)
                {
                    continue;
                }

                // Ignore if the point where the entity hit is below their center
                Vector3 center = context.StartPosition + context.Up * (context.CConfig.Height / 2);
                if (Vector3.Dot(segment.Hit.point - center, context.Up) < 0)
                {
                    continue;
                }

                // Get collision surface normal and its horizontal component
                var roofNormal = segment.Hit.normal;
                var horizontalNormal = Vector3.ProjectOnPlane(roofNormal, context.Up);

                // Stop velocity into the roof
                context.VVelocity = Vector3.zero;
                context.HVelocity = Vector3.ProjectOnPlane(context.HVelocity, horizontalNormal);

                return;
            }
        }

        /// <summary>
        /// Find all colliders overlapping entity and move the entity out of them
        /// Repeat if the object moves in case the depenetration causes a new penetration.
        /// Return the final position
        /// </summary>
        private void Depenetrate(IKinematicsContext context, Vector3 finalPosition)
        {
            for (int depth = 0; depth < context.KConfig.MaxDepenetrationRecursions; depth++)
            {
                bool hasMoved = false;

                Collider[] overlappedCols = KinematicsHelpers.OverlapCharacter(
                    context, finalPosition, GameLayers.PenetrationMask);

                // Negate penetration for any overlapped colliders
                foreach (Collider col in overlappedCols)
                {
                    if (col == context.Collider)
                    {
                        continue;
                    }

                    if (Physics.ComputePenetration(context.Collider, finalPosition, context.NextRotation, col,
                            col.gameObject.transform.position, col.gameObject.transform.rotation,
                            out Vector3 direction, out float distance))
                    {
                        finalPosition += direction * (distance + context.KConfig.SkinWidth);
                        hasMoved = true;
                    }
                }

                // Exit checks if the last overlap check has resulted in no movement
                if (!hasMoved)
                {
                    context.NextPosition = finalPosition;
                    return;
                }
            }
        }

        /// <summary>
        /// Creates a list of all contacts detected by collisions this frame
        /// </summary>
        private void CollectContacts(IKinematicsContext context)
        {
            foreach (var segment in context.MotionPath)
            {
                if (segment.Hit.collider != null)
                {
                    context.ContactHits.Add(new ContactHit()
                    {
                        Col = segment.Hit.collider,
                        Point = segment.Hit.point,
                        Velocity = context.FrameVelocity,
                        Normal = segment.Hit.normal,
                        Type = ContactType.SweepContact,
                    });
                }
            }
        }
    }
}