using Aetherborn.Core.Constants;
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
                //HandleRoofHit(context);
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

                if (Vector3.Angle(segment.Hit.normal, -context.Up) > context.KConfig.RoofAngle)
                {
                    continue;
                }

                Vector3 center = context.StartPosition + context.Up * (context.CConfig.Height / 2);
                if (Vector3.Dot(segment.End - center, context.Up) > 0)
                {
                    continue;
                }

                context.VVelocity = Vector3.zero;
                context.NextPosition = Vector3.ProjectOnPlane(context.NextPosition, context.Up)
                    + Vector3.Project(context.StartPosition, context.Up);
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