using System;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    [Serializable]
    public class PoseDefinition<TPoses> : ScriptableObject
        where TPoses : Enum
    {
        public TPoses PoseName;
        public AnimationClip Pose;
        public PoseSpace space;
    }
}