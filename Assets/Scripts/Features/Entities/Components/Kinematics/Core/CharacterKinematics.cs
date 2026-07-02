using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Kinematic character controller that takes a MotionIntent for the frame and 
    /// updates the character's physics
    /// </summary>
    public class CharacterKinematics : IKinematicsController
    {
        private List<IKinematicsModule> _modules = new List<IKinematicsModule>();

        public void AddModules(params IKinematicsModule[] modules)
        {
            foreach (IKinematicsModule module in modules)
            {
                _modules.Add(module);
            }
            
            _modules.Sort((a, b) => a.Priority.CompareTo(b.Priority));
        }

        /// <summary>
        /// Modules mutate the context based on commands and internal logic.
        /// This method then creates a KinematicsFeedback based on the context and returns it.
        /// </summary>
        public void Tick(IKinematicsContext context, MotionIntent motion)
        {
            context.StartPosition = context.NextPosition;
            context.StartRotation = context.NextRotation;

            foreach (var module in _modules)
            {
                // Check if this module should run based on current state
                if (module.ShouldExecute(context, motion))
                {
                    module.Tick(context, motion);
                }
            }
        }
    }
}