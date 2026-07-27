using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Player
{
    /// <summary>
    /// Reaction state for when an impulse has been applied to the character
    /// </summary>
    public class KnockbackState : State<PlayerInput>
    {
        private float _time;
        private float _duration;
        private Impulse _impulse;
        protected override void OnEnter(CharacterContext ctx, PlayerInput input)
        {
            _time = 0f;
            _impulse = input.Impulse;
            _duration = _impulse.Duration;
        }

        protected override void OnExit(CharacterContext ctx, PlayerInput input)
        {
            
        }

        protected override void OnUpdate(CharacterContext ctx, PlayerInput input)
        {
            _time += Time.fixedDeltaTime;
            if (_time >= _duration)
            {
                RequestExit = true;
                return;
            }

            ctx.Frame.MotionIntent.OverrideVelocity = _impulse.Direction * _impulse.Power;
            ctx.Frame.MotionIntent.OverrideVelocityLerp = 1 - Mathf.Clamp01(_time/_duration);
        }
    }
}