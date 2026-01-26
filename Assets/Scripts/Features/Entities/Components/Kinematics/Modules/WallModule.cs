using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Kinematics module controlling interactions with walls (ledge grabbing, ladders, etc)
    /// </summary>
    public class WallModule : IKinematicsModule
    {
        public ModulePriority Priority { get; } = ModulePriority.Wall;

        public bool ShouldExecute(IKinematicsContext context, MotionIntent motion)
        {
            return !motion.IgnoreGravity && context.LedgeStatus == LedgeStatus.None;
        }

        public void Tick(IKinematicsContext context, MotionIntent motion)
        {
            // Iterate through motion segments; for each, see if the end is an X, XY, or Y
        }
    }
}