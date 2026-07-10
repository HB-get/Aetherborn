using System.Collections.Generic;
using UnityEngine;
using Aetherborn.Entities.Common;


namespace Aetherborn.Entities.Props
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