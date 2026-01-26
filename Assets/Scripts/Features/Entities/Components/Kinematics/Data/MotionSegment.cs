using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Struct used for a segment of a primary sweep
    /// </summary>
    [System.Serializable]
    public struct MotionSegment
    {
        public Vector3 Start { get; }
        public Vector3 End { get; }

        public Vector3 Direction { get; }
        public float Length { get; }

        public RaycastHit Hit { get; }

        public MotionSegment(Vector3 start, Vector3 end, RaycastHit hit)
        {
            Start = start;
            End = end;

            var step = (end - start);
            Direction = step.normalized;
            Length = step.magnitude;

            Hit = hit;
        }
    }
}