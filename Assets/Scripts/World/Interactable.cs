using UnityEngine;
using UnityEngine.Events;
public class Interactable : MonoBehaviour
{
 [SerializeField] string displayName="Предмет";
 [SerializeField] bool canCollect;
 [SerializeField] UnityEvent onUsed;
 public string DisplayName=>displayName;
 public void Configure(string title,bool collectible){displayName=title;canCollect=collectible;}
 public void Use(GameObject user){
  if(canCollect){Inventory inventory=user.GetComponent<Inventory>();if(inventory&&inventory.TryAdd(displayName)){gameObject.SetActive(false);return;}}
  onUsed?.Invoke();
 }
}