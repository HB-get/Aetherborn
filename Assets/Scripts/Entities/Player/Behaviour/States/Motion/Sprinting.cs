using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Leaf motion state for when the character is sprinting fast (sprint button held)
    /// </summary>
    public class Sprinting : State
    {

        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            frame.Motion.TargetHorizontal *= context.CConfig.MaxSprintSpeed;
            frame.Motion.MaxAccel = context.CConfig.SprintAccel;

            frame.Animation.LocomotionSpeed = context.CConfig.MaxSprintSpeed;
        }
    }
}