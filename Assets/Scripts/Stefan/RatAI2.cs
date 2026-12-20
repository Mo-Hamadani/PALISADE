using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
public class RatAI : MonoBehaviour
{
    NavMeshAgent agent;
    public LayerMask Playermask, Flare;

    [SerializeField] Transform player;

    //Patrolling
    public Vector3 walkPoint;
    bool walkPointSet = false;
    public float walkPointRange;

    //Player
    public bool PlayerSeen;
    public float PlayerSightRange;

    bool Fleeing = true;
    Vector3 DistanceToFlare;
    int count;
    Vector3 Lastpos = Vector3.zero;

    [SerializeField] string Link = "Link";
    int chaseLinkMask;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        int areaIndex = NavMesh.GetAreaFromName(Link);
        chaseLinkMask = 3 << areaIndex;
        SetCanUseLinks(false);
    }

    public void SetCanUseLinks(bool canUse)
    {
        if (canUse)
            agent.areaMask |= chaseLinkMask;   // enable the area
        else
            agent.areaMask &= ~chaseLinkMask;  // disable the area
    }
    

    void Update()
    {
        //Checks masks of all scene objects
        PlayerSeen = Physics.CheckSphere(transform.position, PlayerSightRange, Playermask);
        //Collider[] everything = Physics.OverlapSphere(transform.position, 20f);
        //foreach (Collider c in everything)
        {
            //Debug.Log($"{c.name} | layer: {LayerMask.LayerToName(c.gameObject.layer)} | trigger: {c.isTrigger}");
        }
        //Unsticks stuipid AI
        Vector3 pos = transform.position;
        if (Lastpos != pos)
        {
            count = 0;
        }

        if ((pos == Lastpos) && !PlayerSeen)
        {
            count += 1;
            if (count >= 50 * Time.deltaTime)
            {
                //change walkpoint
                SearchWalkPoint();
                count = 0;
            }
        }
        Lastpos = pos;

        //Finds all flares
        Collider[] flares = Physics.OverlapSphere(transform.position, 20f, Flare);
        if (flares.Length > 0)
        {
            //Debug.Log("Flares Detected: " + flares.Length);
            agent.speed = 4f;
            FleeFrom(GetClosest(flares).transform.position, count);
            return;
        }

        //Sets movements otherwise
        agent.speed = 3f;
        if (PlayerSeen) Chasing();
        else Patrolling();

    }



    Collider GetClosest(Collider[] cols)
    {
        //Finds closest rat from array of colliders
        Collider closest = cols[0];
        float best = float.MaxValue;
        foreach (Collider c in cols)
        {
            float d = (c.transform.position - transform.position).sqrMagnitude;
            if (d < best) { best = d; closest = c; }
        }
        return closest;
    }


    void FleeFrom(Vector3 threatPos, int count)
    {
        //Finds direction away from flare
        Vector3 away = transform.position - threatPos;
        away.y = 0f;
        if (away.sqrMagnitude < 0.01f) away = transform.forward; // flare exactly on top of rat
        away.Normalize();

        float randomTurn = Random.Range(-60f, 60f);
        Vector3 fleeDirection = Quaternion.Euler(0f, randomTurn, 0f) * away;
        float RanNum = Random.Range(2, 3);
        Vector3 target = transform.position + fleeDirection * 3 ;

        // Snap to the NavMesh so the destination is valid
        if ((NavMesh.SamplePosition(target, out NavMeshHit hit, 4f, NavMesh.AllAreas))&&Fleeing)
        {
            Fleeing = false;
            //Debug.Log("FLEEING");
            walkPoint = hit.position;
            walkPointSet = true;
            agent.SetDestination(walkPoint);
        }
        DistanceToFlare = transform.position - walkPoint;
        if ((DistanceToFlare.magnitude) < 1f)
        {
            //Debug.Log("Fleeing is false");
            Fleeing = true;
        }
        if (count >= 30 * Time.deltaTime)
        {   
            //Debug.Log("Resetting");
            randomTurn = Random.Range(0, 60f);
            //RanNum = Random.Range(1, 3);
        }
    }


    private void SearchWalkPoint()
    {
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);
        walkPointSet = true;
        agent.SetDestination(walkPoint);
    }

    private void Patrolling()
    {
        SetCanUseLinks(false);
        if (!walkPointSet) SearchWalkPoint();

        //if (walkPointSet)
            //walkPointSet = true;
        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        if (distanceToWalkPoint.magnitude < 0.1f)
            walkPointSet = false;
            //SearchWalkPoint();
    }

    private void Chasing()
    {
        SetCanUseLinks(true);
        agent.SetDestination(player.position);
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, PlayerSightRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, walkPointRange);
    }

}
