using UnityEngine;

namespace Aetherborn.Core.Constants
{
    /// <summary>
    /// A static class to centrally supply game layers and masks
    /// </summary>
    public static class GameLayers
    {
        public const int WallLayer = 9;
        public const int YLayer = 11;
        public const int XyLayer = 12;

        public const int VirtualMask = 1 << 13;
        public const int PenetrationMask = 1 << 6 | 1 << 7 | 1 << 8 | 1 << 9 | 1 << 10 | 1 << 11 | 1 << 12;
        public const int EnvironmentMask = 1 << 9 | 1 << 10 | 1 << 11 | 1 << 12;

        public const int InteractionLayer = 15;
        public static int InteractionMask => 1 << 15;
        
        public const int TempMaskLayer = 16;
        public static int TempMask => 1 << TempMaskLayer;
    }
}