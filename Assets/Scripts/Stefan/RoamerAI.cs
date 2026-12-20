using UnityEngine;
using UnityEngine.AI;
using System.Collections;
public class RoamerAI : MonoBehaviour
{
    public NavMeshAgent agent;
    public LayerMask whatIsObstacle, whatIsPlayer, whatIsFlare;
    private Transform player;

    //Patrolling
    public Vector3 walkpoint;
    bool walkPointSet;
    public float walkPointRange;

    //Attacking
    public float timeBetweenAttacks; 
    bool alreadyAttacked;

    //States
    public float sightRange, attackRange;
    public bool playerInSightRange, playerInAttackRange;


    Vector3 Lastpos = Vector3.zero;
    Vector3 DistanceToFlare;
    int count;
    bool deaggro = false;
    int deaggrocount = 0;
    bool Approaching = true;


    private void Awake()
    {
        player = FindAnyObjectByType<PlayerMovement>().transform;
        agent = GetComponent<NavMeshAgent>();  
    }

    private void Update()
    {
        playerInSightRange = false;

        //Unsticks stuipid AI
        Vector3 pos = transform.position;
        if (Lastpos != pos)
        {
            count = 0;
        }
        if (pos == Lastpos)
        {
            count += 1;
            //Debug.Log(count);
            if (count >= 150)
            {
                //change walkpoint
                //Debug.Log("Unsticky");
                count = 0;
                SearchWalkPoint();
                return;
            }
        }
        Lastpos = pos;
        /////

        //Flare detection ///////
        Collider[] flares = Physics.OverlapSphere(transform.position, sightRange, whatIsFlare);
        if (flares.Length > 0)
        {
            //Debug.Log("Sees flare");
            Approach(GetClosest(flares).transform.position, count);
            return;
        }
        /////////          /////////
        //Debug.Log("Doesn't see flare");
        //No deggro if player isn't on obstacle
        if (!Physics.Raycast(player.position, Vector2.down, 2f, whatIsObstacle))
        {
            deaggro = false;
        }
        //If not deaggroed check for player
        if (!deaggro)
        {
            playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
            //Add to deaggro count if player is unreachable
            if (Physics.Raycast(player.position, Vector3.down, 1f, whatIsObstacle))
            {

                deaggrocount ++;
                if (deaggrocount >= 300 * Time.deltaTime)
                {
                    //Debug.Log("Deaggroed");
                    deaggro = true;
                    deaggrocount = 0;
                }
            }
        }
        //Patrols if deaggro is true or player not in range
        if (!playerInSightRange) Patrolling();
        else ChasePlayer();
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


    void Approach(Vector3 flarePos, int count)
    {
        //Debug.Log("Approach()");
        float randomX = Random.Range(-1f, 1f);
        float randomZ = Random.Range(-1f, 1f);
        Vector3 offset = new Vector3(randomX, 0f, randomZ);
        Vector3 targetPosition = flarePos + offset;
        //Hovers around or tries to reach flare
        if (NavMesh.SamplePosition(targetPosition, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {   
            Approaching = false;
            walkpoint = hit.position;
            agent.SetDestination(walkpoint);
            //Debug.Log("Flare target set");
        }
        DistanceToFlare = transform.position - walkpoint;
        //Classic unsticky 
        if (DistanceToFlare.magnitude < 0.5f || count > 100)
        {
            Debug.Log("DistanceToFlare.magnitude < 0.5f or count bailout");
            //Approaching = true;
        }
    }


    private void Patrolling()
    {
        //Debug.Log("Patrolling");
        if (!walkPointSet) SearchWalkPoint();
        Vector3 distanceToWalkpoint = transform.position - walkpoint;

        //Walkpoint reached
        if (distanceToWalkpoint.magnitude < 2f)
            walkPointSet = false;
    }


    private void SearchWalkPoint()
    {
        //Debug.Log("SearchWalkPoint");
        //walkPointSet = false;

        if (!agent.isOnNavMesh)
            return;

        NavMeshPath path = new NavMeshPath();
    // Finds points to walk at the outer edge of its range
        for (int i = 0; i < 20; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float distance = Random.Range(walkPointRange * 0.8f, walkPointRange);

            Vector3 candidate = transform.position + new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);

            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 1f, agent.areaMask))
                continue;

            if (!agent.CalculatePath(hit.position, path) ||
                path.status != NavMeshPathStatus.PathComplete)
                continue;
            walkpoint = hit.position;
            walkPointSet = true;
            agent.SetDestination(walkpoint);
            //Debug.Log(walkpoint);
            return;
        }
    }

    private void ChasePlayer()
    {
        //Debug.Log("Chasing()");
        agent.SetDestination(player.position);

    }

    private void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, walkPointRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }
}



    // private void SearchWalkPoint()
    // {
    //     float innerRange = walkPointRange / 5;
    //     //Calculate random point in range
    //     float randomZ = Random.value < 0.5f
    //         ? Random.Range(-walkPointRange, -innerRange)
    //         : Random.Range(innerRange, walkPointRange);
    //     float randomX = Random.value < 0.5f
    //         ? Random.Range(-walkPointRange, -innerRange)
    //         : Random.Range(innerRange, walkPointRange);

    //     walkpoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);
    //     walkPointSet = true;
    // }

    // private void AttackPlayer()
    // {
    //     //Make sure enemy doesn't move
    //     // agent.SetDestination(transform.position);

    //     // transform.LookAt(player);

    //     // if (!alreadyAttacked)
    //     // {
    //     //     ///Attack code here
    //     //     //Rigidbody rb = Instantiate(projectile, transform.position, Quaternion.identity).GetComponent<Rigidbody>();

    //     //    // rb.AddForce(transform.forward * 32f, ForceMode.Impulse);
    //     //     //rb.AddForce(transform.up * 8f, ForceMode.Impulse);
        
    //     //     /// 

    //     //     alreadyAttacked = true;
    //     //     Invoke(nameof(ResetAttack), timeBetweenAttacks);
    //     // }
        // }

        // private void ResetAttack()
    // {
    //     alreadyAttacked = false;
    // }