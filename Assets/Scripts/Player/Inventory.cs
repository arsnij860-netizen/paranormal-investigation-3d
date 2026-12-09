using UnityEngine;
using System;
public class Inventory : MonoBehaviour
{
    public const int SlotCount = 3;
    private readonly string[] slots = new string[SlotCount];
    public event Action<int,string> SlotChanged;
    public bool TryAdd(string item)
    {
        for (int i=0;i<slots.Length;i++) if (string.IsNullOrEmpty(slots[i]))
        { slots[i]=item; SlotChanged?.Invoke(i,item); return true; }
        return false;
    }
    public string GetSlot(int i) => i>=0 && i<slots.Length ? slots[i] : null;
    public void ClearSlot(int i) { if(i<0||i>=slots.Length)return; slots[i]=null; SlotChanged?.Invoke(i,null); }
}