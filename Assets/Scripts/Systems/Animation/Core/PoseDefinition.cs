using System;
using UnityEngine;

namespace Aetherborn.Systems.Animation
{
    /// <summary>
    /// Generic scriptable object where animationclip poses can be assigned and
    /// set to a given Poses enum value in the inspector
    /// </summary>
    [Serializable]
    public class PoseDefinition<TPoses> : ScriptableObject
        where TPoses : Enum
    {
        public TPoses poseName;
        public AnimationClip pose;
        public PoseSpace space;
    }
}