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

        /// <summary>
        /// Interacts with the current candidate if there is one
        /// </summary>
        public void TryStartInteract(IActionContext context)
        {
            if (!context.InteractCandidate)
            {
                return;
            }

            context.InteractStatus = InteractStatus.Active;
            context.InteractTarget = context.InteractCandidate;
        }

        /// <summary>
        /// Update Interactions for the current physics frame
        /// </summary>
        public void Tick(IActionContext context)
        {
            FindCandidate(context);
        }

        /// <summary>
        /// Spherecasts to find a candidate for interaction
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

                context.InteractStatus = InteractStatus.Candidate;
                context.InteractCandidate = hitInfo.collider.gameObject;
            }
            else
            {
                context.InteractStatus = InteractStatus.Inactive;
                context.InteractCandidate = null;
            }
        }
    }
}