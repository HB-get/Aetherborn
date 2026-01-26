using UnityEngine;
using System;

namespace Aetherborn.Features.Characters
{
    public interface IKinematicsModule
    {
        int Priority { get; }
        Type[] Dependencies { get; } // Modules this one depends on
        void Process(KinematicsContext context);
    }
}