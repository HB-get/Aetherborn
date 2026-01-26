using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public interface IActionController
    {
        /// <summary>
        /// Updates actions for the current physics frame
        /// </summary>
        public void Tick(IActionContext context, ActionIntent action);
    }
}