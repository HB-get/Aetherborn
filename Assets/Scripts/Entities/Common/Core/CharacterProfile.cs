using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Profile for sharing character configuration across multiple instances.
    /// </summary>
    [CreateAssetMenu(menuName = "Characters/Character Profile", fileName = "NewCharacterProfile", order=0)]
    public class CharacterProfile : ScriptableObject
    {
        [Header("Core Config")]
        public CharacterConfig characterConfig;
        public KinematicsConfig kinematicsConfig;
    }
}