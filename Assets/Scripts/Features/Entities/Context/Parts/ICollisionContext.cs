using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    public interface ICollisionContext
    {
        Collider Collider { get; }
        List<ContactHit> ContactHits { get; }
    }
}