using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Static methods used by multiple kinematics modules
    /// </summary>
    public class KinematicsHelpers
    {
        public static Collider[] OverlapCharacter(IKinematicsContext context, Vector3 position, int mask)
        {
            return Physics.OverlapCapsule(position + context.Up * context.CConfig.Radius,
                    position + context.Up * (context.CConfig.Height - context.CConfig.Radius),
                    context.CConfig.Radius, mask);
        }

        /// <summary>
        /// Returns how high the bottom centre of the entity's capsule should be above a sloped ground
        /// When the edge of the capsule is resting on a higher point on that ground
        /// </summary>
        public static float GetSphereBaseHeightOnSlope(IKinematicsContext context, Vector3 groundNormal)
        {
            float t = Vector3.Angle(groundNormal, context.Up) * Mathf.Deg2Rad;
            return context.CConfig.Radius * (Mathf.Sin(t) * Mathf.Tan(t) + Mathf.Cos(t) - 1);
        }
    }
}