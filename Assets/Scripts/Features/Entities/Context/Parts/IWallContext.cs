using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public interface IWallContext
    {
        WallStatus WallStatus { get; set; }
        LedgeStatus LedgeStatus { get; set; }
    }
}