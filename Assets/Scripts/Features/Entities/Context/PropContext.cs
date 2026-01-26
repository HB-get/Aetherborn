using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;


namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Contains dynamic values used by props to share and persist data
    /// </summary>
    public class PropContext : IContactsContext
    {
        public Collider Collider { get; }

        public List<ContactHit> ContactHits { get; } = new List<ContactHit>();


        public PropContext(
            Collider collider)
        {
            Collider = collider;
        }
    }
}