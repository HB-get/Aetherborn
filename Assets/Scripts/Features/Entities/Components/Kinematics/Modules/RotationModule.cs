using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Kinematics module to determine the character model rotation
    /// </summary>
    public class RotationModule : IKinematicsModule
    {
        public ModulePriority Priority { get; } = ModulePriority.Rotation;

        public bool ShouldExecute(IKinematicsContext context, MotionIntent motion)
        {
            return !motion.IgnoreRotation;
        }

        public void Tick(IKinematicsContext context, MotionIntent motion)
        {
            UpdateRotation(context, motion);
        }

        /// <summary>
        /// Determine the new rotation for the character
        /// </summary>
        void UpdateRotation(IKinematicsContext context, MotionIntent motion)
        {
            if (motion.TargetRotation != Vector3.zero)
            {
                context.Forward = motion.TargetRotation;
            }
            else if (context.Forward == Vector3.zero)
            {
                return;
            }

            Quaternion targetRotation = Quaternion.LookRotation(context.Forward, context.Up);

            if (context.WallStatus == WallStatus.None && context.IsGrounded)
            {
                Vector3 movement = Vector3.ProjectOnPlane(context.NextPosition - context.StartPosition, context.Up);
                float tilt = context.KConfig.MaxAccelerationTilt * Mathf.Clamp01(
                    ((movement.magnitude - context.KConfig.MinTiltSpeed) / context.KConfig.MaxTiltSpeed));
                Quaternion accelerationTilt = Quaternion.AngleAxis(tilt, Vector3.Cross(context.Up, context.Forward));
                context.NextRotation = accelerationTilt * targetRotation;
            }
        }
    }
}