using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public interface IMotionQuery
    {
        List<MotionSegment> MotionPath { get; }
    }
}