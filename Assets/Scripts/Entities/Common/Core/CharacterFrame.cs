using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Contains dynamic data for characters that is reset each frame
    /// </summary>
    public class CharacterFrame
    {
        // --- Intent ---
        public MotionIntent MotionIntent { get; } = new();
        public ActionIntent ActionIntent { get; } = new();
        public AnimationIntent AnimationIntent { get; } = new();
        
        // --- Spatial ---
        public Vector3 NextPosition { get; set; }
        public Quaternion NextRotation { get; set; }
        public Vector3 StartPosition { get; private set; }
        public Quaternion StartRotation { get; private set; }
        
        public Vector3 RealVelocity { get; set; }
        
        // --- Motion / collisions ---
        public List<MotionSegment> MotionPath { get; } = new ();
        public List<ContactHit> ContactHits { get; } = new ();
        
        public void Reset()
        {
            MotionIntent.Reset();
            ActionIntent.Reset();
            AnimationIntent.Reset();

            StartPosition = NextPosition;
            StartRotation = NextRotation;
            
            MotionPath.Clear();
            ContactHits.Clear();
        }
    }
}