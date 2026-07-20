using Aetherborn.Core.Services;
using Aetherborn.Core.Constants;
using System;
using UnityEngine;
using static UnityEngine.GameObject;

namespace Aetherborn.Systems.Cameras
{
    public enum CameraModes
    {
        LockedOn,
        Fixed,
        Follow,
        Free,
    }
    /// <summary>
    /// Main camera that follows the player
    /// Note: This class is deprecated and will be replaced. It is kept around only for testing purposes until replaced.
    /// </summary>
    public class ThirdPersonCamera : MonoBehaviour
    {
        private InputService.CameraInputChannel _cameraInputs;
        private GameSettingsService _settings;
        private int _collisionMask;
        private bool _lookSubscribed;
        [SerializeField] private Transform follow;
        [SerializeField] private Transform player;
        [SerializeField] private Collider myCollider;
        [SerializeField] private CameraConfig cameraConfig;

        [SerializeField] private float distanceAway = 6f;
        [SerializeField] private float distanceUp = 2f;
        [SerializeField] private float followRotation;
        [SerializeField] private float yOffset = 1f;
        [SerializeField] private bool canFreeLook = true;
        [SerializeField] private CameraModes mode = CameraModes.Follow;

        // Internal calculation values
        private Vector3 _lookPoint;
        private Vector3 _correctTargetPosition;
        private Vector3 _velocity;
        private float _freeDistanceUp;
        private GameObject _player;
        

        private void Awake()
        {
            if (follow == null)
            {
                Debug.LogError("ThirdPersonCamera: Follow transform not set. Camera input disabled.", this);
                enabled = false;
                return;
            }

            _collisionMask = GameLayers.EnvironmentMask;

            _cameraInputs = ServiceManager.GetService<InputService>().Camera;
            _settings = ServiceManager.GetService<GameSettingsService>();

            if (mode == CameraModes.Free)
            {
                SubscribeLook();
            }
            _cameraInputs.Zoom += OnZoom;
            _cameraInputs.FreeLook += OnFreeLook;
        }
        
        private void Start()
        {
            _player = FindGameObjectWithTag("Player");
        }

        /// <summary>
        /// Register methods called by input
        /// </summary>
        private void OnEnable()
        {
            if (_cameraInputs == null)
            {
                return;
            }

            if (mode == CameraModes.Free)
            {
                SubscribeLook();
            }
            _cameraInputs.Zoom += OnZoom;
            _cameraInputs.FreeLook += OnFreeLook;
        }

        /// <summary>
        /// Deregister methods called by input
        /// </summary>
        private void OnDisable()
        {
            if (_cameraInputs == null)
            {
                return;
            }

            UnsubscribeLook();
            _cameraInputs.Zoom -= OnZoom;
            _cameraInputs.FreeLook -= OnFreeLook;
        }

        /// <summary>
        /// Changes the current movement mode of the camera
        /// </summary>
        private void ChangeMode(CameraModes newMode)
        {
            if (_cameraInputs == null)
            {
                mode = newMode;
                return;
            }

            mode = newMode;
            switch (mode)
            {
                case CameraModes.LockedOn:
                case CameraModes.Fixed:
                    break;
                case CameraModes.Follow:
                    UnsubscribeLook();
                    break;
                case CameraModes.Free:
                    SubscribeLook();
                    followRotation =
                        Vector3.SignedAngle(follow.forward, _lookPoint - transform.position, Vector3.up);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        /// Updates the camera's position depending on the mode
        /// </summary>
        private void FixedUpdate()
        {
            if (!player)
            {
                player = _player ? _player.transform : null;
                if (!player)
                {
                    return;
                }
            }

            follow.position = player.position;
            _lookPoint = follow.position + Vector3.up * yOffset;

            switch (mode)
            {
                case CameraModes.LockedOn:
                    LockedOnMovementUpdate();
                    break;
                case CameraModes.Fixed:
                    FixedMovementUpdate();
                    break;
                case CameraModes.Follow:
                    FollowMovementUpdate();
                    break;
                case CameraModes.Free:
                    FreeMovementUpdate();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        /// Update for when the player is locked on to something
        /// </summary>
        private void LockedOnMovementUpdate()
        {

        }

        /// <summary>
        /// Update for a location where the camera is set to a fixed position
        /// </summary>
        private void FixedMovementUpdate()
        {

        }

        /// <summary>
        /// Update for when the player has free control over the camera
        /// </summary>
        private void FreeMovementUpdate()
        {
            Vector3 lookDirection =
                Vector3.ProjectOnPlane(Quaternion.AngleAxis(followRotation, Vector3.up) * follow.forward, Vector3.up);
            Vector3 targetPosition = _lookPoint + Vector3.up * _freeDistanceUp - lookDirection * distanceAway;
            transform.position = CollisionRepel(Vector3.SmoothDamp(transform.position, targetPosition, ref _velocity, cameraConfig.freeSmoothTime));
            transform.LookAt(_lookPoint, Vector3.up);
        }

        /// <summary>
        /// Update for when the camera is automatically following the player
        /// </summary>
        private void FollowMovementUpdate()
        {
            Vector3 targetPosition;
            if (_correctTargetPosition != Vector3.zero)
            {
                targetPosition = _correctTargetPosition;
                targetPosition = Vector3.ProjectOnPlane(targetPosition, Vector3.up) +
                                 Vector3.Project(_lookPoint, Vector3.up) + Vector3.up * distanceUp;
                if (_velocity.sqrMagnitude < 0.5f)
                {
                    _correctTargetPosition = Vector3.zero;
                }
            }
            else
            {
                Vector3 lookDirection = _lookPoint - transform.position;
                lookDirection -= Vector3.up * Vector3.Dot(lookDirection, Vector3.up);
                lookDirection.Normalize();

                targetPosition = _lookPoint + Vector3.up * distanceUp - lookDirection * distanceAway;
            }
            FollowClearObstructions(targetPosition);
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref _velocity, cameraConfig.followSmoothTime);
            transform.LookAt(_lookPoint, Vector3.up);
        }

        /// <summary>
        /// Gets a rotation for the camera around the target if the view of it is obscured
        /// </summary>
        private void FollowClearObstructions(Vector3 newPosition)
        {
            Vector3 lookPointToCamera = (newPosition - _lookPoint).normalized;
            if (!Physics.Raycast(_lookPoint, lookPointToCamera, out RaycastHit hit, distanceAway, _collisionMask)
                && !Physics.SphereCast(
                    new Ray(_lookPoint + lookPointToCamera * cameraConfig.obstructionCheckStartDistance,
                        lookPointToCamera),
                    cameraConfig.obstructionCheckRadius, out hit, distanceAway, _collisionMask))
            {
                return;
            }

            Vector3 normalLine = Vector3.Project(hit.point - _lookPoint, -hit.normal);
            normalLine -= normalLine.normalized * cameraConfig.followClearRotationAdjustment;
            normalLine = Vector3.ProjectOnPlane(normalLine, Vector3.up);
            if (normalLine == Vector3.zero)
            {
                return;
            }
            Vector3 orthogonalLine = Vector3.Cross(Vector3.up, hit.normal);
            float distSqr = Mathf.Pow(distanceAway, 2);
            float normalSqr = normalLine.sqrMagnitude;
            if (normalSqr >= distSqr)
            {
                return;
            }
            orthogonalLine = orthogonalLine.normalized * Mathf.Sqrt(distSqr - normalSqr);
            orthogonalLine = Vector3.ProjectOnPlane(orthogonalLine, Vector3.up);
            _correctTargetPosition = _lookPoint + normalLine + orthogonalLine;
        }

        /// <summary>
        /// Use ComputePenetration to keep the camera's sphere collider from intersecting other colliders to prevent clipping
        /// </summary>
        private Vector3 CollisionRepel(Vector3 position, int depth = 0)
        {
            bool hasMoved = false;
            // ReSharper disable once Unity.PreferNonAllocApi
            Collider[] colliders = Physics.OverlapSphere(position, cameraConfig.collisionRadius, _collisionMask);

            foreach (Collider col in colliders)
            {
                // Ignore check for own collider
                if (col == myCollider)
                {
                    continue;
                }

                // Otherwise move the minimum vector until no longer overlapping
                if (!Physics.ComputePenetration(
                        myCollider, position, transform.rotation,
                        col, col.gameObject.transform.position, col.gameObject.transform.rotation,
                        out Vector3 direction, out float distance))
                {
                    continue;
                }

                position += direction * distance;
                hasMoved = true;
            }

            if (hasMoved && depth < cameraConfig.maxCollisionDepth)
            {
                CollisionRepel(position, depth + 1);
            }
            return position;
        }

        #region Input handling
        /// <summary>
        /// Updates angles when the moues is moved, for free look
        /// </summary>
        private void OnLook(Vector2 direction)
        {
            float delta = Time.deltaTime;

            if (direction.x != 0f)
            {
                followRotation += direction.x * (cameraConfig.movementSpeedH * delta) + 360f;
                followRotation %= 360;
            }

            if (direction.y != 0f)
            {
                _freeDistanceUp = Mathf.Clamp(
                    _freeDistanceUp + direction.y * (cameraConfig.movementSpeedV * (delta * _settings.CameraInvertedY)),
                    cameraConfig.minHeight, cameraConfig.maxHeight);
            }
        }

        /// <summary>
        /// Updates the zoom level of the camera when the mouse wheel is scrolled
        /// </summary>
        private void OnZoom(float zoomInput)
        {
            float delta = Time.deltaTime;

            switch (zoomInput)
            {
                case > 0:
                    distanceAway -= cameraConfig.zoomSpeed * delta;
                    break;
                case < 0:
                    distanceAway += cameraConfig.zoomSpeed * delta;
                    break;
            }

            distanceAway = Mathf.Clamp(distanceAway, cameraConfig.minZoom, cameraConfig.maxZoom);
        }

        /// <summary>
        /// Switches the camera mode between follow and free look when the key for it is pressed 
        /// </summary>
        private void OnFreeLook(bool freeLook)
        {
            if (canFreeLook)
            {
                ChangeMode(freeLook ? CameraModes.Free : CameraModes.Follow);
            }
        }
        #endregion

        private void SubscribeLook()
        {
            if (_cameraInputs == null || _lookSubscribed)
            {
                return;
            }

            _cameraInputs.Look += OnLook;
            _lookSubscribed = true;
        }

        private void UnsubscribeLook()
        {
            if (_cameraInputs == null || !_lookSubscribed)
            {
                return;
            }

            _cameraInputs.Look -= OnLook;
            _lookSubscribed = false;
        }
    }
}