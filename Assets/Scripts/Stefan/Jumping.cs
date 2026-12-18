using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyJump : MonoBehaviour
{
    private NavMeshAgent agent;
    private bool jumping;

    public float jumpHeight = 2f;
    public float jumpDuration = 0.5f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (agent.isOnOffMeshLink && !jumping)
        {
            Debug.Log("ewgdzxg");
            StartCoroutine(Jump());
        }
    }

    IEnumerator Jump()
    {
        jumping = true;

        agent.updatePosition = false;

        Vector3 start = transform.position;
        Vector3 end = agent.currentOffMeshLinkData.endPos;

        float timer = 0f;

        while (timer < jumpDuration)
        {
            timer += Time.deltaTime;

            float t = timer / jumpDuration;

            Vector3 position = Vector3.Lerp(start, end, t);

            position.y += Mathf.Sin(t * Mathf.PI) * jumpHeight;

            transform.position = position;

            yield return null;
        }

        transform.position = end;

        agent.CompleteOffMeshLink();

        agent.updatePosition = true;

        jumping = false;
    }
}

