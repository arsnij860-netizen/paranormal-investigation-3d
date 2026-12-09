using UnityEngine;
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] Camera viewCamera;
    [SerializeField] float interactDistance = 2.5f;
    [SerializeField] LayerMask interactMask = ~0;
    public void Interact()
    {
        if (!viewCamera) return;
        if (Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out RaycastHit hit, interactDistance, interactMask, QueryTriggerInteraction.Ignore))
        {
            Interactable target = hit.collider.GetComponentInParent<Interactable>();
            if (target) target.Use(gameObject);
        }
    }
}