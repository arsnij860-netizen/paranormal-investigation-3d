using UnityEngine;
using UnityEngine.EventSystems;
public class MobileLookArea : MonoBehaviour, IDragHandler, IPointerUpHandler
{
 [SerializeField] PlayerController player;
 public void Setup(PlayerController target){player=target;}
 public void OnDrag(PointerEventData e){if(player)player.SetLookInput(e.delta*.12f);}
 public void OnPointerUp(PointerEventData e){if(player)player.ClearLookInput();}
 void LateUpdate(){if(player)player.ClearLookInput();}
}