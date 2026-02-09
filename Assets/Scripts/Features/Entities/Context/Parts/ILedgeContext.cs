using Aetherborn.Features.Entities;
using UnityEngine;

namespace Aetherborn
{
    public interface ILedgeContext
    {
        LedgeStatus LedgeStatus { get; }

        bool HitLedge { get; }
        Vector3 LedgePoint { get; }
        float LedgeHeightDelta { get; }
    }
}