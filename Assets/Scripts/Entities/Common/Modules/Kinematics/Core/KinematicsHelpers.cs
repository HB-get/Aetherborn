using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Static methods used by multiple kinematics modules
    /// </summary>
    public static class KinematicsHelpers
    {
        public static Collider[] OverlapCharacter(float radius, float height, Vector3 position, int mask)
        {
            Collider[] overlapResults = Physics.OverlapCapsule(position + Vector3.up * radius, 
                position + Vector3.up * (height - radius), 
                radius, mask);

            return overlapResults;
        }

        /// <summary>
        /// Returns how high the bottom centre of the entity's capsule should be above a sloped ground
        /// When the edge of the capsule is resting on a higher point on that ground
        /// </summary>
        public static float GetSphereBaseHeightOnSlope(float radius, Vector3 groundNormal)
        {
            float t = Vector3.Angle(groundNormal, Vector3.up) * Mathf.Deg2Rad;
            return radius * (Mathf.Sin(t) * Mathf.Tan(t) + Mathf.Cos(t) - 1);
        }
    }
}