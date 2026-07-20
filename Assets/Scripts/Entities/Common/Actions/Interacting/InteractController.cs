using Aetherborn.Core.Constants;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Controls the player interacting with valid targets
    /// </summary>
    public class InteractController
    {
        private const float MaxRange = 3f;
        private const float CastRadius = 1f;

        private GameObject _interactionCandidate;

        /// <summary>
        /// Interacts with the current candidate if there is one
        /// </summary>
        public void TryStartInteract(IActionContext context)
        {
            if (!_interactionCandidate)
            {
                return;
            }
            
            context.InteractTarget = _interactionCandidate;
        }

        /// <summary>
        /// Update Interactions for the current physics frame
        /// </summary>
        public void Tick(IActionContext context)
        {
            FindCandidate(context);
        }

        public void EndInteract(IActionContext context)
        {
            context.InteractTarget = null;
        }

        /// <summary>
        /// Spherecasts to set interaction candidate if one is found
        /// </summary>
        private void FindCandidate(IActionContext context)
        {
            // Get all interactions
            if (Physics.SphereCast(
                new Ray(context.NextPosition + context.Up * (CastRadius / 2), context.Forward),
                CastRadius,
                out RaycastHit hitInfo,
                MaxRange,
                GameLayers.InteractionMask
                ))
            {
                if (!_interactionCandidate)
                {
                    // Raise event for interaction target found
                }
                _interactionCandidate = hitInfo.collider.gameObject;
            }
            else
            {
                if (_interactionCandidate)
                {
                    // Raise event for interaction target lost
                }
                _interactionCandidate = null;
            }
            
            Debug.Log(_interactionCandidate);
        }
    }
}