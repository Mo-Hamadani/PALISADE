using System;
using System.Collections;
using UnityEngine;

public class FieldOfView : MonoBehaviour
{
    public float radius;
    [Range(0,360)]
    public float angle;

    public GameObject playerRef;

    public LayerMask targetMask, flareMask, obstructionMask;

    public bool canSeePlayer;
    public bool canSeeFlare;
    public Transform flaretarget;

    private void Start()
    {
        playerRef = FindAnyObjectByType<PlayerMovement>().gameObject;
        StartCoroutine(FOVRoutine());
    }

    private IEnumerator FOVRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(0.2f);

        while (true)
        {
            yield return wait;
            FieldOfViewCheck();
        }
    }

    private void FieldOfViewCheck()
    {
        Collider[] rangeChecks = Physics.OverlapSphere(transform.position, radius, targetMask);
        Collider[] flareChecks = Physics.OverlapSphere(transform.position, radius, flareMask);
        if (flareChecks.Length != 0)
        {
            Debug.Log("Sees flare");
            flaretarget = flareChecks[0].transform;
            Vector3 directionToFlare = (flaretarget.position - transform.position).normalized;

            if (Vector3.Angle(transform.forward, directionToFlare) < angle / 2)
            {
                float distanceToFlareTarget = Vector3.Distance(transform.position, flaretarget.position);
                
                if (!Physics.Raycast(transform.position, directionToFlare, distanceToFlareTarget, obstructionMask))
                {
                    canSeeFlare = true;
                    return;
                }
                else
                {
                    canSeeFlare = false;
                }
            }
            else
                canSeeFlare = false;
            
        }
        else if (canSeeFlare)
            canSeeFlare = false;


        if (rangeChecks.Length != 0)
        {
            Transform target = rangeChecks[0].transform;
            Vector3 directionToTarget = (target.position - transform.position).normalized;

            if (Vector3.Angle(transform.forward, directionToTarget) < angle / 2)
            {
                float distanceToTarget = Vector3.Distance(transform.position, target.position);

                if (!Physics.Raycast(transform.position, directionToTarget, distanceToTarget, obstructionMask))
                {
                    canSeePlayer = true;
                }
                else
                {   
                    Debug.Log("Obstructed");
                    canSeePlayer = false;
                }
            }
            else
                canSeePlayer = false;
        }
        else if (canSeePlayer)
            canSeePlayer = false;
    } 
    
}
