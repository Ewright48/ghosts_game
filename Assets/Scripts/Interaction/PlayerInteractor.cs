using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float interactRadius = 1.2f;
    [SerializeField] private LayerMask interactableMask = ~0;

    private InteractableObject currentTarget;

    private void Update()
    {
        if (InteractionUI.Instance != null && !InteractionUI.Instance.CanPlayerInteract)
            return;

        FindNearestInteractable();

        if (currentTarget != null && Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (currentTarget.CanInteract())
                InteractionUI.Instance.ShowFor(currentTarget);
        }
    }

    private void FindNearestInteractable()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position, interactRadius, interactableMask);

        InteractableObject nearest = null;
        float bestDist = float.MaxValue;

        foreach (var hit in hits)
        {
            var obj = hit.GetComponentInParent<InteractableObject>();
            if (obj == null || !obj.CanInteract()) continue;

            float dist = Vector2.Distance(transform.position, obj.transform.position);
            if (dist < bestDist)
            {
                bestDist = dist;
                nearest = obj;
            }
        }

        currentTarget = nearest;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}