using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// KinematicsController module to determine the character model rotation
    /// </summary>
    public class RotationModule : IKinematicsModule
    {
        public ModulePriority Priority => ModulePriority.Rotation;

        public bool ShouldExecute(CharacterContext ctx)
        {
            return !ctx.Frame.MotionIntent.IgnoreRotation;
        }

        public void Tick(CharacterContext ctx)
        {
            UpdateRotation(ctx);
        }

        /// <summary>
        /// Determine the new rotation for the character
        /// </summary>
        private void UpdateRotation(CharacterContext ctx)
        {
            if (ctx.Frame.MotionIntent.TargetRotation != Vector3.zero)
            {
                ctx.Status.Forward = ctx.Frame.MotionIntent.TargetRotation;
            }
            else if (ctx.Status.Forward == Vector3.zero)
            {
                return;
            }

            Quaternion targetRotation = Quaternion.LookRotation(ctx.Status.Forward, Vector3.up);

            if (ctx.Status.WallStatus != WallStatus.None || !ctx.Status.IsGrounded)
            {
                return;
            }

            Vector3 movement = Vector3.ProjectOnPlane(ctx.Frame.NextPosition - ctx.Frame.StartPosition, Vector3.up);
            float tilt = ctx.Config.maxAccelerationTilt * Mathf.Clamp01(
                (movement.magnitude - ctx.Config.minTiltSpeed) / ctx.Config.maxTiltSpeed);
            Quaternion accelerationTilt = Quaternion.AngleAxis(tilt, Vector3.Cross(Vector3.up, ctx.Status.Forward));
            ctx.Frame.NextRotation = accelerationTilt * targetRotation;
        }
    }
}