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
        public ContactResolver contacts;
        private PropContext _context;

        private void Awake()
        {
            contacts = GetComponent<ContactResolver>();
            _context = new PropContext(GetComponent<Collider>());
        }

        private void FixedUpdate()
        {
            contacts.ProcessContacts(_context);
        }
    }
}