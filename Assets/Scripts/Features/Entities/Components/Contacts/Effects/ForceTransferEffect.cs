using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Contact effect for applying an impulse to a rigidbody
    /// </summary>
    [CreateAssetMenu(fileName = "Force Transfer", menuName = "Contact Effects/Force Transfer", order = 0)]
    public class ForceTransferEffect : ContactEffect
    {
        [SerializeField] private float _pushForce = 1;
        
        public override bool CanApply(ContactSourceTypes other)
        {
            return base.CanApply(other) && true;
        }

        public override void Apply(GameObject gameObject, ContactHit hit)
        {
            if (gameObject.TryGetComponent<Rigidbody>(out var rb))
            {
                if (hit.Velocity == null)
                {
                    Debug.Log("No velocity");
                    return;
                }

                Vector3 impulse = hit.Velocity * _pushForce;
                rb.AddForce(impulse, ForceMode.Impulse);
            }
        }
    }
}