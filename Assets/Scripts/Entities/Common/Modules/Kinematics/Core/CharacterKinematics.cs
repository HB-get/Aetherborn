using System.Collections.Generic;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Kinematic character controller that takes a MotionIntent for the frame and 
    /// updates the character's physics
    /// </summary>
    public class CharacterKinematics : IKinematicsController
    {
        private readonly List<IKinematicsModule> _modules = new ();

        public CharacterKinematics(params IKinematicsModule[] modules)
        {
            foreach (IKinematicsModule module in modules)
            {
                _modules.Add(module);
            }
            
            _modules.Sort((a, b) => a.Priority.CompareTo(b.Priority));
        }

        /// <summary>
        /// Modules mutate the ctx based on commands and internal logic.
        /// This method then creates a KinematicsFeedback based on the ctx and returns it.
        /// </summary>
        public void Tick(CharacterContext ctx)
        {
            foreach (IKinematicsModule module in _modules)
            {
                // Check if this module should run based on current state
                if (module.ShouldExecute(ctx))
                {
                    module.Tick(ctx);
                }
            }
        }
    }
}