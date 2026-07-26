namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Interface for the character kinematics controller
    /// </summary>
    public interface IKinematicsController
    {
        /// <summary>
        /// Update the kinematics for the current physics frame
        /// </summary>
        public void Tick(CharacterContext ctx);
    }
}