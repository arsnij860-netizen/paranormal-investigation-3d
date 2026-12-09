using UnityEngine;
public class EvidenceSensor : MonoBehaviour
{
    public enum EvidenceType { EMF, FreezingTemperature, UV }
    [SerializeField] EvidenceType type;
    [SerializeField] float radius=4f, strength=1f;
    [SerializeField] LayerMask ghostMask;
    public float ReadValue()
    {
        Collider[] hits=Physics.OverlapSphere(transform.position,radius,ghostMask);
        return hits.Length==0 ? 0f : Mathf.Clamp01(strength/Mathf.Max(1f,Vector3.Distance(transform.position,hits[0].transform.position)));
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color=type==EvidenceType.EMF?Color.green:type==EvidenceType.FreezingTemperature?Color.cyan:Color.magenta;
        Gizmos.DrawWireSphere(transform.position,radius);
    }
}