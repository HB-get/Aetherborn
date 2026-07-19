using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Reaction state for when an impulse has been applied to the character
    /// </summary>
    public class KnockbackState : State
    {
        private float _time;
        private float _duration;
        private Impulse _impulse;
        protected override void OnEnter(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            _time = 0f;
            _impulse = input.Impulse;
            _duration = _impulse.duration;
        }

        protected override void OnExit(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            
        }

        protected override void OnUpdate(IBehaviourContext context, PlayerInput input, ref BehaviourFrame frame)
        {
            _time += Time.deltaTime;
            if (_time >= _duration)
            {
                RequestExit = true;
                return;
            }

            frame.motion.overrideVelocity = _impulse.direction * _impulse.power;
            frame.motion.overrideVelocityLerp = 1 - Mathf.Clamp01(_time/_duration);
        }
    }
}