using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Interface for the character kinematics controller
    /// </summary>
    public interface IKinematicsController
    {
        /// <summary>
        /// Add a new module to the kinematics controller that will be processed each frame
        /// </summary>
        public void AddModules(params IKinematicsModule[] module);
        /// <summary>
        /// Update the kinematics for the current physics frame
        /// </summary>
        public void Tick(IKinematicsContext context, MotionIntent motion);
    }
}