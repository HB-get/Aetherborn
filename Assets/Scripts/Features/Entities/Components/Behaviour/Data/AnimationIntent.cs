using System.Collections.Generic;
using Aetherborn.Features.Animation;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// A component of behaviour frames, communicates intent for animations
    /// </summary>
    public struct AnimationIntent
    {
        public static AnimationIntent Default => new AnimationIntent()
        {
            Triggers = new()
        };

        public List<AnimationTrigger> Triggers;
    }
}