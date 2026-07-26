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
        public void TryStartInteract(CharacterContext ctx)
        {
            if (!_interactionCandidate)
            {
                return;
            }
            
            ctx.Status.InteractTarget = _interactionCandidate;
        }

        public void EndInteract(CharacterContext ctx)
        {
            ctx.Status.InteractTarget = null;
        }

        /// <summary>
        /// Spherecasts to set interaction candidate if one is found
        /// </summary>
        public void TryFindCandidate(CharacterContext ctx)
        {
            // Get all interactions
            if (Physics.SphereCast(
                new Ray(ctx.Frame.NextPosition + Vector3.up * (CastRadius / 2), ctx.Status.Forward),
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
        }
    }
}