namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// KinematicsController module controlling interactions with walls (ledge grabbing, ladders, etc)
    /// </summary>
    public class WallModule : IKinematicsModule
    {
        public ModulePriority Priority => ModulePriority.Wall;

        public bool ShouldExecute(CharacterContext ctx)
        {
            return !ctx.Frame.MotionIntent.IgnoreGravity && ctx.Status.LedgeStatus == LedgeStatus.None;
        }

        public void Tick(CharacterContext ctx)
        {
            // Iterate through motion segments; for each, see if the end is an X, XY, or Y
        }
    }
}