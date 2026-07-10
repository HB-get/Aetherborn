using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public interface IActionController
    {
        /// <summary>
        /// Updates actions for the current physics frame
        /// </summary>
        public void Tick(IActionContext context, ActionIntent action);
    }
}