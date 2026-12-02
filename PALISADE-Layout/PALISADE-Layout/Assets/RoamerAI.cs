using UnityEngine;
using UnityEngine.AI;
using System.Collections;
public class RoamerAI : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform player;
    public LayerMask whatIsGround, whatIsPlayer;
    [SerializeField] LayerMask Default;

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
    int count;
    int aggrocount;

    private void Update()
    {
        Debug.Log("Aggro Count ");
        Vector3 pos = transform.position;
    
        if (Lastpos != pos)
        {
            count = 0;
        }

        if (pos == Lastpos)
        {
            count += 1;
            if (count >= 200)
            {
                //change walkpoint
                SearchWalkPoint();
                count = 0;
            }
        }

        //Check for sight and attack range
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        //playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

        if (!playerInSightRange) Patrolling();
        else ChasePlayer();

        Lastpos = pos;
    }

    
    private void Awake()
    {
        player = GameObject.FindGameObjectsWithTag("Player")[0].transform;
        agent = GetComponent<NavMeshAgent>();
    }


    private void Patrolling()
    {
        if (!walkPointSet) SearchWalkPoint();

        if (walkPointSet)
            agent.SetDestination(walkpoint);

        Vector3 distanceToWalkpoint = transform.position - walkpoint;

        //Walkpoint reached
        if (distanceToWalkpoint.magnitude < 1f)
            walkPointSet = false;
    }

    private void SearchWalkPoint()
    {
        //Calculate random point in range
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkpoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        if (Physics.Raycast(walkpoint, -transform.up, 2f, whatIsGround))
            walkPointSet = true;
    }


    private void ChasePlayer()
    {
        if (Physics.Raycast(player.position, Vector3.down, 2f, Default))
        {
            Debug.Log("Player is not on the ground");
            Patrolling();
        }

        else;
        {
            Debug.Log("Hunting");
            agent.SetDestination(player.position);
        }

    }


    private void AttackPlayer()
    {
        //Make sure enemy doesn't move
        // agent.SetDestination(transform.position);

        // transform.LookAt(player);

        // if (!alreadyAttacked)
        // {
        //     ///Attack code here
        //     //Rigidbody rb = Instantiate(projectile, transform.position, Quaternion.identity).GetComponent<Rigidbody>();

        //    // rb.AddForce(transform.forward * 32f, ForceMode.Impulse);
        //     //rb.AddForce(transform.up * 8f, ForceMode.Impulse);
        
        //     /// 

        //     alreadyAttacked = true;
        //     Invoke(nameof(ResetAttack), timeBetweenAttacks);
        // }
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    private void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }
}

