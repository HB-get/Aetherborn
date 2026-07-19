using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// KinematicsController module controlling interactions with walls (ledge grabbing, ladders, etc)
    /// </summary>
    public class WallModule : IKinematicsModule
    {
        public ModulePriority Priority => ModulePriority.Wall;

        public bool ShouldExecute(IKinematicsContext context, MotionIntent motion)
        {
            return !motion.ignoreGravity && context.LedgeStatus == LedgeStatus.None;
        }

        public void Tick(IKinematicsContext context, MotionIntent motion)
        {
            // Iterate through motion segments; for each, see if the end is an X, XY, or Y
        }
    }
}