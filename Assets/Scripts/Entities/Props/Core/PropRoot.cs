using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Props
{
    /// <summary>
    /// A controller class placed on all props to coordinate their functionality
    /// </summary>
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(ContactResolver))]
    public abstract class PropRoot : MonoBehaviour
    {
        private ContactResolver _contacts;

        private void Awake()
        {
            _contacts = GetComponent<ContactResolver>();
        }
    }
}