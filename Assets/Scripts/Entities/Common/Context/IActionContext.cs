using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public interface IActionContext
    {
        Vector3 NextPosition { get; }
        Vector3 Up { get; }
        Vector3 Forward { get; }
        Collider Collider { get; }
        List<ContactHit> ContactHits { get; }
        IAttack Attack { get; set; }
        GameObject InteractTarget { get; set; }
    }

}