using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Contains dynamic values used by characters to share and persist data
    /// </summary>
    public sealed class CharacterContext
    {
        public GameObject GameObject { get; private set; }
        public Transform Transform { get; private set; }
        public Collider Collider { get; private set; }
        
        public CharacterConfig Config { get; }
        public CharacterStatus Status { get; } = new();
        public CharacterFrame Frame { get; } = new();

        public CharacterContext(CharacterConfig config, GameObject gameObject, Transform transform, Collider collider)
        {
            GameObject = gameObject;
            Transform = transform;
            Collider = collider;
            
            Config = config;
            
            Frame.NextPosition = transform.position;
            Frame.NextRotation = transform.rotation;
        }
        
        public void FrameReset()
        {
            Frame.Reset();
        }
    }
}