using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// KinematicsController module to determine the character model rotation
    /// </summary>
    public class RotationModule : IKinematicsModule
    {
        public ModulePriority Priority => ModulePriority.Rotation;

        public bool ShouldExecute(IKinematicsContext context, MotionIntent motion)
        {
            return !motion.ignoreRotation;
        }

        public void Tick(IKinematicsContext context, MotionIntent motion)
        {
            UpdateRotation(context, motion);
        }

        /// <summary>
        /// Determine the new rotation for the character
        /// </summary>
        private void UpdateRotation(IKinematicsContext context, MotionIntent motion)
        {
            if (motion.targetRotation != Vector3.zero)
            {
                context.Forward = motion.targetRotation;
            }
            else if (context.Forward == Vector3.zero)
            {
                return;
            }

            Quaternion targetRotation = Quaternion.LookRotation(context.Forward, context.Up);

            if (context.WallStatus != WallStatus.None || !context.IsGrounded)
            {
                return;
            }

            Vector3 movement = Vector3.ProjectOnPlane(context.NextPosition - context.StartPosition, context.Up);
            float tilt = context.KConfig.maxAccelerationTilt * Mathf.Clamp01(
                ((movement.magnitude - context.KConfig.minTiltSpeed) / context.KConfig.maxTiltSpeed));
            Quaternion accelerationTilt = Quaternion.AngleAxis(tilt, Vector3.Cross(context.Up, context.Forward));
            context.NextRotation = accelerationTilt * targetRotation;
        }
    }
}