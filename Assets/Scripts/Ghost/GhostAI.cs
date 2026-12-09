using UnityEngine;
using UnityEngine.AI;
[RequireComponent(typeof(NavMeshAgent))]
public class GhostAI : MonoBehaviour
{
    public enum State { Patrol, Investigate, Chase, Search }
    [SerializeField] Transform player;
    [SerializeField] Transform[] patrolPoints;
    [SerializeField] float detectionRange=11f, fieldOfView=100f, loseSightAfter=4f, searchDuration=5f;
    NavMeshAgent agent; State state; int patrolIndex; float lastSeenTime, searchUntil;
    void Awake() => agent=GetComponent<NavMeshAgent>();
    void Start() { state=State.Patrol; GoToNextPoint(); }
    void Update()
    {
        if(!player)return;
        if(CanSeePlayer()) { lastSeenTime=Time.time; state=State.Chase; }
        else if(state==State.Chase && Time.time-lastSeenTime>loseSightAfter)
        { state=State.Search; agent.SetDestination(player.position); searchUntil=Time.time+searchDuration; }
        switch(state)
        {
            case State.Chase: agent.SetDestination(player.position); break;
            case State.Search: if(Time.time>=searchUntil){state=State.Patrol;GoToNextPoint();} break;
            case State.Patrol: if(!agent.pathPending && agent.remainingDistance<0.5f)GoToNextPoint(); break;
        }
    }
    bool CanSeePlayer()
    {
        Vector3 origin=transform.position+Vector3.up*1.6f, target=player.position+Vector3.up;
        Vector3 dir=target-origin;
        if(dir.magnitude>detectionRange || Vector3.Angle(transform.forward,dir)>fieldOfView*.5f)return false;
        if(Physics.Raycast(origin,dir.normalized,out RaycastHit hit,detectionRange,~0,QueryTriggerInteraction.Ignore))
            return hit.transform==player || hit.transform.IsChildOf(player);
        return false;
    }
    void GoToNextPoint()
    {
        if(patrolPoints==null||patrolPoints.Length==0)return;
        agent.SetDestination(patrolPoints[patrolIndex].position);
        patrolIndex=(patrolIndex+1)%patrolPoints.Length;
    }
    public void HearNoise(Vector3 position,float duration=6f)
    {
        if(state==State.Chase)return;
        state=State.Investigate; agent.SetDestination(position); searchUntil=Time.time+duration;
    }
}