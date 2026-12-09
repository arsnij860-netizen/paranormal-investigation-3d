using UnityEngine;
public class MobileActionBridge : MonoBehaviour
{
    [SerializeField] PlayerInteractor interactor;
    [SerializeField] Light flashlight;
    public void PressInteract() => interactor?.Interact();
    public void ToggleFlashlight() { if(flashlight)flashlight.enabled=!flashlight.enabled; }
}