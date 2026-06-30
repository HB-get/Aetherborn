using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aetherborn.Core.Services
{
    /// <summary>
    /// A service to get game-wide player configurable settings
    /// </summary>
    public sealed class GameSettingsService : IService
    {
        public float CameraInvertedY { get; private set; } = -1f;
    }
}
