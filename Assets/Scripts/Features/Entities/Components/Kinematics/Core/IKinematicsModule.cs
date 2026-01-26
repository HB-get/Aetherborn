using UnityEngine;
using System;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Interface for kinematics modules
    /// </summary>
    public interface IKinematicsModule
    {
        /// <summary>
        /// Defines the order in which modules will be executed
        /// </summary>
        ModulePriority Priority { get; }

        /// <summary>
        /// Returns true if the module should execute for the current physics frame
        /// </summary>
        bool ShouldExecute(IKinematicsContext context, MotionIntent motion);

        /// <summary>
        /// Execute the module for the current physics frame
        /// </summary>
        void Tick(IKinematicsContext context, MotionIntent motion);
    }
}