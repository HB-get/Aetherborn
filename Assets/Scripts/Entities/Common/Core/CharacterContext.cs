using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Contains dynamic values used by characters to share and persist data
    /// </summary>
    [System.Serializable]
    public sealed class CharacterContext :
        IBehaviourContext,
        IKinematicsContext,
        IActionContext,
        IContactsContext,
        IAnimationContext
    {
        // --- Unity refs ---
        public GameObject GameObject { get; }
        public Transform Transform { get; }
        public Collider Collider { get; }

        // --- Spatial ---
        public Vector3 NextPosition { get; set; }
        public Quaternion NextRotation { get; set; }
        public Vector3 StartPosition { get; set; }
        public Quaternion StartRotation { get; set; }

        public Vector3 Up { get; set; }
        public Vector3 Forward { get; set; }

        // --- Velocity ---
        public Vector3 Velocity => HVelocity + VVelocity;
        public Vector3 FrameVelocity { get; set; } = Vector3.zero;
        public Vector3 HVelocity { get; set; } = Vector3.zero;
        public Vector3 VVelocity { get; set; } = Vector3.zero;

        // --- Grounding ---
        public bool IsGrounded { get; set; } = true;
        public GroundInfo Ground { get; set; } = GroundInfo.Default;
        public IMovingPlatform MovingPlatform { get; set; }

        // --- Wall ---
        public WallStatus WallStatus { get; set; } = WallStatus.None;

        // --- Ledge ---
        public LedgeStatus LedgeStatus { get; set; } = LedgeStatus.None;
        public bool HitLedge { get; set; }
        public Vector3 LedgePoint { get; set; }
        public float LedgeHeightDelta { get; set; }

        // --- Motion / collisions ---
        public List<MotionSegment> MotionPath { get; } = new ();
        public List<ContactHit> ContactHits { get; } = new ();

        // --- Config ---
        public CharacterConfig CConfig { get; }
        public KinematicsConfig KConfig { get; }

        // --- Gameplay state ---
        public JumpState JumpState { get; set; } = JumpState.None;
        public InteractStatus InteractStatus { get; set; } = InteractStatus.Inactive;
        public IAttack Attack { get; set; }
        public GameObject InteractTarget { get; set; }
        public GameObject InteractCandidate { get; set; }

        public CharacterContext(
            CharacterConfig cconfig,
            KinematicsConfig kconfig,
            GameObject gameObject,
            Transform transform,
            Collider collider)
        {
            CConfig = cconfig;
            KConfig = kconfig;
            GameObject = gameObject;
            Transform = transform;
            Collider = collider;

            Up = Transform.up;
            Forward = Transform.forward;

            StartPosition = NextPosition = Transform.position;
            StartRotation = NextRotation = Transform.rotation;
        }
    }
}