using UnityEngine;
using UnityEngine.EventSystems;
public class MobileMoveButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
 [SerializeField] PlayerController player;
 [SerializeField] Vector2 direction;
 public void Setup(PlayerController target, Vector2 axis){player=target;direction=axis;}
 public void OnPointerDown(PointerEventData e){if(player)player.SetMoveInput(direction);}
 public void OnPointerUp(PointerEventData e){if(player)player.SetMoveInput(Vector2.zero);}
 public void OnPointerExit(PointerEventData e){if(player)player.SetMoveInput(Vector2.zero);}
}