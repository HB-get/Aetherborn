using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Leaf motion state when the character is walking slowly
    /// </summary>
    public class Walking : State
    {

        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {

        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            frame.Motion.TargetHorizontal *= context.CConfig.MaxWalkSpeed;
            frame.Motion.MaxAccel = context.CConfig.WalkAccel;

            frame.Animation.LocomotionSpeed = context.CConfig.MaxWalkSpeed;
        }
    }
}