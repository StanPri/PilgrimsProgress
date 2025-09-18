using UnityEngine;
using PilgrimsProgress.Environment;

namespace PilgrimsProgress.Player
{
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Transform interactionOrigin;
        [SerializeField] private float radius = 1.5f;
        [SerializeField] private LayerMask interactableMask;

        private Interactable current;

        private void Update()
        {
            Scan();
            if (Input.GetButtonDown("Submit"))
            {
                current?.TryInteract(gameObject);
            }
        }

        private void Scan()
        {
            var hits = Physics2D.OverlapCircleAll(interactionOrigin.position, radius, interactableMask);
            current = null;
            float best = float.MaxValue;

            foreach (var hit in hits)
            {
                if (hit.TryGetComponent(out Interactable interactable))
                {
                    float distance = Vector2.Distance(interactionOrigin.position, hit.transform.position);
                    if (distance < best)
                    {
                        best = distance;
                        current = interactable;
                    }
                }
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (!interactionOrigin) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(interactionOrigin.position, radius);
        }
#endif
    }
}
