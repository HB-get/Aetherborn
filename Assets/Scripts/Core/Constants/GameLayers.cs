// ReSharper disable MemberCanBePrivate.Global
namespace Aetherborn.Core.Constants
{
    /// <summary>
    /// A static class to centrally supply game layers and masks
    /// </summary>
    public static class GameLayers
    {
        public const int Player = 6;
        public const int PlayerMask = 1 << Player;
        public const int Entities = 7;
        public const int EntitiesMask = 1 << Entities;
        public const int Objects = 8;
        public const int ObjectsMask = 1 << Objects;
        public const int Wall = 9;
        public const int WallMask = 1 << Wall;
        public const int YLayer = 11;
        public const int YLayerMask = 1 << YLayer;
        public const int XyLayer = 12;
        public const int XyLayerMask = 1 << XyLayer;
        public const int Virtual = 13;
        public const int VirtualMask = 1 << Virtual;
        public const int Attack = 14;
        public const int AttackMask = 1 << Attack;
        public const int Interact = 15;
        public const int InteractMask = 1 << Interact;
        public const int Temp = 16;
        public const int TempMask = 1 << Temp;

        public const int EnvironmentMask = WallMask |
                                           YLayerMask |
                                           XyLayerMask;
        public const int PenetrationMask = PlayerMask |
                                           EntitiesMask |
                                           ObjectsMask |
                                           EnvironmentMask;
        
        
    }
}