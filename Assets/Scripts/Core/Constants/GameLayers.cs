using UnityEngine;

namespace Aetherborn.Core.Constants
{
    /// <summary>
    /// A static class to centrally supply game layers and masks
    /// </summary>
    public static class GameLayers
    {
        public static int WallLayer = 9;
        public static int YLayer = 11;
        public static int XyLayer = 12;

        public static int VirtualMask = 1 << 13;
        public static int PenetrationMask = 1 << 6 | 1 << 7 | 1 << 8 | 1 << 9 | 1 << 10 | 1 << 11 | 1 << 12;
        public static int EnvironmentMask = 1 << 9 | 1 << 10 | 1 << 11 | 1 << 12;

        public static int InteractionLayer = 15;
        public static int InteractionMask => 1 << 15;
        
        public static int TempMaskLayer = 16;
        public static int TempMask => 1 << TempMaskLayer;
    }
}