using UnityEngine;
using UnityEngine.EventSystems;
public class MobileMoveButton : MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IPointerExitHandler
{
 [SerializeField] PlayerController player; [SerializeField] Vector2 direction;
 public void Setup(PlayerController p,Vector2 d){player=p;direction=d;}
 public void OnPointerDown(PointerEventData e){if(player)player.SetMoveInput(direction);}
 public void OnPointerUp(PointerEventData e){if(player)player.SetMoveInput(Vector2.zero);}
 public void OnPointerExit(PointerEventData e){if(player)player.SetMoveInput(Vector2.zero);}
}
public class MobileLookArea : MonoBehaviour,IDragHandler,IPointerUpHandler
{
 [SerializeField] PlayerController player;
 public void Setup(PlayerController p){player=p;}
 public void OnDrag(PointerEventData e){if(player)player.SetLookInput(e.delta*.12f);}
 public void OnPointerUp(PointerEventData e){if(player)player.ClearLookInput();}
 void LateUpdate(){if(player)player.ClearLookInput();}
}