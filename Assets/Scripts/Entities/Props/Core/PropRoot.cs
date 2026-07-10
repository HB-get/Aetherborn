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
        public ContactResolver Contacts;
        public PropContext Context;
        
        void Awake()
        {
            Contacts = GetComponent<ContactResolver>();
            Context = new PropContext(GetComponent<Collider>());
        }

        private void FixedUpdate()
        {
            Contacts.ProcessContacts(Context);
        }
    }
}