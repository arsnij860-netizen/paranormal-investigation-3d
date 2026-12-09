using UnityEngine;
using UnityEngine.AI;
[RequireComponent(typeof(NavMeshAgent))]
public class GhostAI : MonoBehaviour
{
 public enum State { Patrol, Investigate, Chase, Search }
 [SerializeField] Transform player;
 [SerializeField] Transform[] patrolPoints;
 [SerializeField] float detectionRange=12f, fieldOfView=110f, loseSightAfter=4f, searchDuration=7f, hearingRange=8f;
 NavMeshAgent agent; State state; int patrolIndex; float lastSeenTime, stateUntil, stuckTimer; Vector3 lastKnownPosition;
 public State CurrentState => state;
 void Awake(){ agent=GetComponent<NavMeshAgent>(); agent.speed=2.7f; agent.acceleration=8f; agent.angularSpeed=220f; agent.obstacleAvoidanceType=ObstacleAvoidanceType.HighQualityObstacleAvoidance; agent.autoRepath=true; }
 void Start(){ state=State.Patrol; GoToNextPoint(); }
 public void Configure(Transform target, Transform[] points){player=target;patrolPoints=points;}
 void Update(){
  if(!agent.isOnNavMesh)return;
  if(player&&CanSeePlayer()){lastSeenTime=Time.time;lastKnownPosition=player.position;state=State.Chase;}
  else if(state==State.Chase&&Time.time-lastSeenTime>=loseSightAfter){state=State.Search;stateUntil=Time.time+searchDuration;SetDestination(lastKnownPosition);}
  switch(state){
   case State.Patrol: if(!agent.pathPending&&(!agent.hasPath||agent.remainingDistance<.65f))GoToNextPoint(); break;
   case State.Investigate: if(!agent.pathPending&&(!agent.hasPath||agent.remainingDistance<.8f)){state=State.Search;stateUntil=Time.time+3f;} break;
   case State.Chase: if(player)SetDestination(player.position); break;
   case State.Search: if(Time.time>=stateUntil){state=State.Patrol;GoToNextPoint();} break;
  }
  if(agent.velocity.sqrMagnitude<.04f&&agent.hasPath&&!agent.pathPending)stuckTimer+=Time.deltaTime;else stuckTimer=0;
  if(stuckTimer>2.2f){stuckTimer=0;agent.ResetPath();if(state==State.Chase&&player)SetDestination(player.position);else if(state==State.Investigate)SetDestination(lastKnownPosition);else GoToNextPoint();}
 }
 bool CanSeePlayer(){
  Vector3 origin=transform.position+Vector3.up*1.45f,target=player.position+Vector3.up;
  Vector3 dir=target-origin;float distance=dir.magnitude;
  if(distance>detectionRange||Vector3.Angle(transform.forward,dir)>fieldOfView*.5f)return false;
  if(Physics.Raycast(origin,dir.normalized,out RaycastHit hit,distance,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))return hit.transform==player||hit.transform.IsChildOf(player);
  return false;
 }
 void GoToNextPoint(){
  if(patrolPoints==null||patrolPoints.Length==0)return;
  for(int n=0;n<patrolPoints.Length;n++){Transform p=patrolPoints[patrolIndex];patrolIndex=(patrolIndex+1)%patrolPoints.Length;if(p&&NavMesh.SamplePosition(p.position,out NavMeshHit hit,2f,NavMesh.AllAreas)){agent.SetDestination(hit.position);return;}}
 }
 void SetDestination(Vector3 p){if(NavMesh.SamplePosition(p,out NavMeshHit hit,3f,NavMesh.AllAreas))agent.SetDestination(hit.position);}
 public void HearNoise(Vector3 p,float duration=6f){if(state==State.Chase||Vector3.Distance(transform.position,p)>hearingRange)return;lastKnownPosition=p;state=State.Investigate;stateUntil=Time.time+duration;SetDestination(p);}
}