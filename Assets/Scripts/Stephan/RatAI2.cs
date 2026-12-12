using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class RatAI : MonoBehaviour
{
    NavMeshAgent NavMesh;
    public LayerMask Ground, Playermask;

    public Transform player;

    //Patrolling
    public Vector3 walkPoint;
    bool walkPointSet = false;
    public float walkPointRange;

    //Player
    public bool PlayerSeen;
    public float PlayerSightRange;


    private void Awake()
    {
        NavMesh = GetComponent<NavMeshAgent>();
    }


    private void Start()
    {
        //StartCoroutine(Checked());
    }
    // Update is called once per frame

    private IEnumerator Checked()
    {
        WaitForSeconds wait = new WaitForSeconds(0.3f);

        while (true)
        {
            yield return wait;
            Patrolling();
        }

    }
    

    void Update()
    {
        PlayerSeen = Physics.CheckSphere(transform.position, PlayerSightRange, Playermask);
        if (PlayerSeen) Chasing();
        else Patrolling();
    }



    private void SearchWalkPoint()
    {
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);
        if (!walkPointSet)
        {
            walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);
        }
        //walkPointSet = true;
        NavMesh.SetDestination(walkPoint);
        Debug.Log(walkPoint);
    }

    private void Patrolling()
    {
        if (!walkPointSet) SearchWalkPoint();
            walkPointSet = true;

        if (walkPointSet)
            walkPointSet = true;
        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        if (distanceToWalkPoint.magnitude < 0.1f)
            walkPointSet = false;
            SearchWalkPoint();
            Debug.Log(walkPointSet + " walkpointSet false too close");
    }

    private void Chasing()
    {
        NavMesh.SetDestination(player.position);
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, PlayerSightRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, walkPointRange);
    }

}
