using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public interface IContactsContext
    {
        Collider Collider { get; }
        List<ContactHit> ContactHits { get; }
    }

}