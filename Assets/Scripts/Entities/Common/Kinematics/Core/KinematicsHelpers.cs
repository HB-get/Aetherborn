using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Static methods used by multiple kinematics modules
    /// </summary>
    public static class KinematicsHelpers
    {
        private static readonly Collider[] OverlapResults = new Collider[10];
        
        public static Collider[] OverlapCharacter(IKinematicsContext context, Vector3 position, int mask)
        {
            Physics.OverlapCapsuleNonAlloc(position + context.Up * context.CConfig.radius, 
                position + context.Up * (context.CConfig.height - context.CConfig.radius), 
                context.CConfig.radius, OverlapResults, mask);

            return OverlapResults;
        }

        /// <summary>
        /// Returns how high the bottom centre of the entity's capsule should be above a sloped ground
        /// When the edge of the capsule is resting on a higher point on that ground
        /// </summary>
        public static float GetSphereBaseHeightOnSlope(IKinematicsContext context, Vector3 groundNormal)
        {
            float t = Vector3.Angle(groundNormal, context.Up) * Mathf.Deg2Rad;
            return context.CConfig.radius * (Mathf.Sin(t) * Mathf.Tan(t) + Mathf.Cos(t) - 1);
        }
    }
}